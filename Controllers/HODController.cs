// Controllers/HodController.cs
using Leave_Management_System.Models;
using Leave_Management_System.Models.ViewModels;
using Leave_Management_System.Services.Implementations;
using Leave_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuGet.Packaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Leave_Management_System.Controllers
{
    [Authorize(Roles = "HOD")]
    public class HODController : Controller
    {
        private readonly ILeaveService _leaveService;
        private readonly INotificationService _notificationService;
        private readonly IUserService _userService;

        public HODController(ILeaveService leaveService, INotificationService notificationService, IUserService userService)
        {
            _leaveService = leaveService;
            _notificationService = notificationService; // keep your naming consistent
            _notificationService = notificationService;
            _userService = userService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var hodId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(hodId))
                return Forbid();

            var hodUser = await _userService.GetByIdAsync(hodId);
            if (hodUser == null)
                return NotFound("HOD user not found.");

            var hodDepartmentId = hodUser.DepartmentId;

            // 1) Requests directly pending for this HOD (existing)
            var pendingForHod = await _leaveService.GetPendingForSupervisorAsync(hodId);

            // 2) Requests approved by supervisors in this department and now awaiting HOD final approval
            //    This uses a new service method; see suggested signature below.
            var supervisorApproved = await _leaveService.GetSupervisorApprovedPendingForDepartmentAsync(hodDepartmentId);

            // Merge and deduplicate by request Id (supervisorApproved may overlap with pendingForHod)
            var combined = new List<LeaveRequest>();
            if (pendingForHod != null) combined.AddRange(pendingForHod);
            if (supervisorApproved != null)
            {
                foreach (var r in supervisorApproved)
                {
                    if (!combined.Any(x => x.Id == r.Id))
                        combined.Add(r);
                }
            }

            // Map to view model
            var deptRequests = combined.Select(r => new DepartmentLeaveRequestViewModel
            {
                Id = r.Id,
                UserId = r.UserId,
                EmployeeId = r.EmployeeId ?? string.Empty,
                FullName = r.User?.FullName ?? string.Empty,
                LeaveTypeName = r.LeaveType?.Name ?? string.Empty,
                Title = r.Title,
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                Status = r.Status ?? string.Empty,
                Feedback = r.Feedback ?? string.Empty
            }).ToList();

            var vm = new HODDashboardViewModel
            {
                Profile = new UserProfileViewModel
                {
                    Id = hodUser.Id,
                    FullName = hodUser.FullName,
                    Email = hodUser.Email,
                    Role = "HOD",
                    DepartmentName = hodUser.Department?.Name ?? string.Empty
                },
                DepartmentLeaveRequests = deptRequests,
                PendingRequests = deptRequests.Count(x => string.Equals(x.Status, "Pending", StringComparison.OrdinalIgnoreCase)),
                ApprovedRequests = deptRequests.Count(x => x.Status != null && x.Status.IndexOf("approved", StringComparison.OrdinalIgnoreCase) >= 0),
                RejectedRequests = deptRequests.Count(x => x.Status != null && x.Status.IndexOf("rejected", StringComparison.OrdinalIgnoreCase) >= 0),
                TotalEmployees = await _userService.GetDepartmentEmployeeCountAsync(hodDepartmentId)
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, string? feedback)
        {
            var approverId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(approverId))
                return Forbid();

            try
            {
                await _leaveService.ApproveAsync(id, approverId, feedback);

                var request = await _leaveService.GetByIdAsync(id);
                if (request?.User != null)
                {
                    var approver = await _userService.GetByIdAsync(approverId);
                    await _notificationService.NotifyApprovalAsync(request.User, request, approver);
                }

                TempData["Success"] = "Request approved.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while approving the request.";
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string feedback)
        {
            var approverId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(approverId))
                return Forbid();

            if (string.IsNullOrWhiteSpace(feedback))
            {
                TempData["Error"] = "Feedback is required to reject a request.";
                return RedirectToAction(nameof(Dashboard));
            }

            try
            {
                await _leaveService.RejectAsync(id, approverId, feedback);

                var request = await _leaveService.GetByIdAsync(id);
                if (request?.User != null)
                {
                    var approver = await _userService.GetByIdAsync(approverId);
                    await _notificationService.NotifyRejectionAsync(request.User, request, approver);
                }

                TempData["Success"] = "Request rejected.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while rejecting the request.";
            }

            return RedirectToAction(nameof(Dashboard));
        }
    }
}