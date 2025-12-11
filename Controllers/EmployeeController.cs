// Controllers/EmployeeController.cs
using Leave_Management_System.Models;
using Leave_Management_System.Models.ViewModels;
using Leave_Management_System.Services.Implementations;
using Leave_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Leave_Management_System.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly ILeaveService _leaveService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly IUserService _userService;
        private readonly INotificationService _notify;
        private readonly ILogger<EmployeeController> _logger;

        public EmployeeController(ILeaveService leaveService, ILeaveTypeService leaveTypeService, IUserService userService, INotificationService notify, ILogger<EmployeeController> logger)
        {
            _leaveService = leaveService;
            _leaveTypeService = leaveTypeService;
            _userService = userService;
            _notify = notify;
            _logger = logger;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Forbid(); // or return RedirectToAction("Login");


            var requests = await _leaveService.GetByUserAsync(userId);

            var myRequests = requests.Select(r => new LeaveRequestViewModel
            {
                Id = r.Id,
                Title = r.Title,
                Status = r.Status,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                CreatedAt = r.CreatedAt,
                LeaveTypeName = r.LeaveType?.Name ?? "",
                EmployeeName = r.User?.FullName ?? "",
                EmployeeId = r.EmployeeId

            }).ToList();

            // ✅ Compute total approved days taken
            int approvedDaysTaken = requests
                .Where(r => r.Status == "Approved")
                .Sum(r => (int)(r.EndDate.Date - r.StartDate.Date).TotalDays + 1);

            // ✅ Example: fixed annual allowance
            const int annualAllowanceDays = 22;
            int leaveBalanceDays = annualAllowanceDays - approvedDaysTaken;
            int remainingDays = Math.Max(annualAllowanceDays - approvedDaysTaken, 0);

            if (leaveBalanceDays < 0) leaveBalanceDays = 0;

            // ✅ Optional: per-type balances (example allowances)
            var allowancesByType = new Dictionary<string, int>
            {
                ["Annual"] = 22,
                ["Sick"] = 10,
                ["Study"] = 5
            };

            var balancesByType = new Dictionary<string, int>();
            foreach (var kvp in allowancesByType)
            {
                var typeName = kvp.Key;
                var allowance = kvp.Value;

                int taken = requests
                    .Where(r => r.Status == "Approved" && (r.LeaveType?.Name ?? "") == typeName)
                    .Sum(r => (int)(r.EndDate.Date - r.StartDate.Date).TotalDays + 1);

                balancesByType[typeName] = Math.Max(allowance - taken, 0);
            }

            // ✅ Current leave status (today)
            var today = DateTime.Today;
            var current = requests.FirstOrDefault(r =>
                r.Status == "Approved" &&
                r.StartDate.Date <= today &&
                r.EndDate.Date >= today);

            string currentStatus = current != null
                ? $"On approved {current.LeaveType?.Name ?? "leave"}: {current.Title} ({current.StartDate:yyyy-MM-dd} to {current.EndDate:yyyy-MM-dd})"
                : (requests.Any(r => r.Status == "Pending") ? "Pending request(s) under review" : "No current leave");

            // ✅ Next upcoming approved leave
            var nextUpcoming = requests
                .Where(r => r.Status == "Approved" && r.StartDate.Date > today)
                .OrderBy(r => r.StartDate)
                .FirstOrDefault();


            var vm = new EmployeeDashboardViewModel
            {
                MyRequests = myRequests,
                PendingCount = myRequests.Count(r => r.Status == "Pending"),
                ApprovedCount = myRequests.Count(r => r.Status == "Approved"),
                RejectedCount = myRequests.Count(r => r.Status == "Rejected"),
                LeaveBalance = new LeaveBalanceViewModel
                {
                    EntitledDays = annualAllowanceDays,
                    UsedDays = approvedDaysTaken,
                    RemainingDays = remainingDays
                }



            };

            return View(vm);
        }

        // GET: Apply for leave
        [HttpGet]
        public async Task<IActionResult> Apply()
        {
            ViewBag.LeaveTypes = await _leaveTypeService.GetAllAsync();
            return View(new EmployeeApplyLeaveViewModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today
            });
        }

        // POST: Apply for leave
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(EmployeeApplyLeaveViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.LeaveTypes = await _leaveTypeService.GetAllAsync();
                return View(model);
            }

            if (model.EndDate < model.StartDate)
            {
                ModelState.AddModelError("", "End date cannot be earlier than start date.");
                ViewBag.LeaveTypes = await _leaveTypeService.GetAllAsync();
                return View(model);
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();
            // fetch user to get EmployeeId
            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
            {
                ModelState.AddModelError("", "Unable to find user.");
                ViewBag.LeaveTypes = await _leaveTypeService.GetAllAsync();
                return View(model);
            }

            // Build view model and set EmployeeId from the seeded user record
            var vm = new EmployeeApplyLeaveViewModel
            {
                EmployeeId = user.EmployeeId,
               
                StartDate = DateTime.Today,
                EndDate = DateTime.Today,
                FullName = user.FullName
            };


            // determine supervisor id reliably (server-side)
            var supervisor = await _userService.GetSupervisorForUserAsync(userId);
            var supervisorId = supervisor?.Id;

            // Build request using server-side authoritative values
            var request = new LeaveRequest
            {
                UserId = userId,
                FullName = user.FullName,
                EmployeeId = user.EmployeeId,
                LeaveTypeId = model.LeaveTypeId,   // prefer id
                LeaveTypeName = model.LeaveType,
                Title = model.Title,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                Status = "Pending",
                Feedback = string.Empty,
                SupervisorId = supervisorId   // may be null if no supervisor found
            };

            await _leaveService.CreateAsync(request);

            // notify supervisor only if we resolved one
            if (!string.IsNullOrWhiteSpace(supervisorId))
            {
                var sup = supervisor ?? await _userService.GetByIdAsync(supervisorId);
                if (sup != null)
                {
                    try { await _notify.NotifySupervisorNewRequestAsync(sup, request); }
                    catch (Exception ex) { _logger?.LogError(ex, "Notify failed"); }
                }
            }
            TempData["Success"] = "Your leave request has been submitted.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public async Task<IActionResult> MyLeaveRequests()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var requests = await _leaveService.GetByUserAsync(userId);

            // Map to VM items
            var items = requests.Select(r => new LeaveRequestViewModel
            {
                Id = r.Id,
                Title = r.Title,
                EmployeeId = r.EmployeeId,
                Status = r.Status,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                LeaveTypeName = r.LeaveType?.Name ?? "",
                EmployeeName = r.User?.FullName ?? ""
            }).ToList();

            var vm = new MyLeaveRequestsViewModel
            {
                Pending = items.Where(i => i.Status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                               .OrderBy(i => i.StartDate).ToList(),
                Approved = items.Where(i => i.Status.Contains("Approved", StringComparison.OrdinalIgnoreCase))
                                .OrderByDescending(i => i.StartDate).ToList(),
                Rejected = items.Where(i => i.Status.Contains("Rejected", StringComparison.OrdinalIgnoreCase))
                                .OrderByDescending(i => i.StartDate).ToList()
            };

            return View(vm);
        }

    }
}