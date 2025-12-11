using Leave_Management_System.Models.ViewModels;
using Leave_Management_System.Services.Implementations;
using Leave_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Leave_Management_System.Controllers
{
    [Authorize(Roles = "Supervisor")]
    public class SupervisorController : Controller
    {
        private readonly ILeaveService _leaveService;
        private readonly INotificationService _notificationService;
        private readonly IUserService _userService;
        private readonly ILogger<SupervisorController> _logger;

        public SupervisorController(
            ILeaveService leaveService,
            INotificationService notificationService,
            IUserService userService,
            ILogger<SupervisorController> logger)
        {
            _leaveService = leaveService;
            _notificationService = notificationService;
            _userService = userService;
            _logger = logger;
        }

        // GET: /Supervisor/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var supervisorId = GetCurrentSupervisorId();
            if (supervisorId == null) return Forbid();

            // The service should include User and LeaveType
            var pendingRequests = await _leaveService.GetPendingForSupervisorAsync(supervisorId);
            _logger.LogInformation("Supervisor {SupervisorId} pending requests: {Count}", supervisorId, pendingRequests?.Count() ?? 0);

            var pendingVMs = pendingRequests.Select(r => new LeaveRequestViewModel
            {
                Id = r.Id,
                Title = r.Title,
                Status = r.Status,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                LeaveTypeName = r.LeaveType?.Name ?? "",
                EmployeeName = r.User?.FullName ?? "",
                EmployeeId = r.EmployeeId,
                Email = r.User?.Email ?? "",
                PhoneNumber = r.User?.PhoneNumber ?? ""
            }).ToList();

            var vm = new SupervisorDashboardViewModel { PendingRequests = pendingVMs };
            ViewBag.PendingCount = pendingVMs.Count;
            return View(vm);
        }

        // POST: /Supervisor/Approve
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, string feedback)
        {
            var supervisorId = GetCurrentSupervisorId();
            if (supervisorId == null) return Forbid();

            try
            {
                // perform approval (service should record who approved)
                await _leaveService.ApproveAsync(id, supervisorId, feedback);

                // reload request and employee
                var request = await _leaveService.GetByIdAsync(id);
                if (request?.User != null)
                {
                    // fetch the acting approver user (current supervisor or HOD)
                    var approver = await _userService.GetByIdAsync(supervisorId);

                    // pass the approver so notification shows only the acting user's details
                    await _notificationService.NotifyApprovalAsync(request.User, request, approver);
                }

                TempData["Success"] = "Request approved.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Approve failed for request {Id}", id);
                TempData["Error"] = "An error occurred while approving the request.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        // POST: /Supervisor/Reject
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string feedback)
        {
            var supervisorId = GetCurrentSupervisorId();
            if (supervisorId == null) return Forbid();

            try
            {
                // perform rejection (service should record who rejected and feedback)
                await _leaveService.RejectAsync(id, supervisorId, feedback);

                // reload request and employee
                var request = await _leaveService.GetByIdAsync(id);
                if (request?.User != null)
                {
                    // fetch the acting approver user (current supervisor or HOD)
                    var approver = await _userService.GetByIdAsync(supervisorId);

                    // pass the approver so notification shows only the acting user's details
                    await _notificationService.NotifyRejectionAsync(request.User, request, approver);
                }

                TempData["Success"] = "Request rejected.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reject failed for request {Id}", id);
                TempData["Error"] = "An error occurred while rejecting the request.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        // Helper: fetch the current user’s id (or null)
        private string? GetCurrentSupervisorId()
            => User.FindFirstValue(ClaimTypes.NameIdentifier);
    }
}