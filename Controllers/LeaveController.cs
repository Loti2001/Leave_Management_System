// Controllers/LeaveController.cs
using Leave_Management_System.Models;
using Leave_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Leave_Management_System.Controllers
{

    [Authorize(Roles = "Employee")]
    public class LeaveController : Controller
    {
        private readonly ILeaveService _leaveService;
        private readonly ILeaveTypeService _leaveTypeService;

        public LeaveController(ILeaveService leaveService, ILeaveTypeService leaveTypeService)
        {
            _leaveService = leaveService;
            _leaveTypeService = leaveTypeService;
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.LeaveTypes = await _leaveTypeService.GetAllAsync();
            return View();
        }
        [Authorize(Roles = "Employee")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LeaveRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            request.UserId = userId;
            request.Status = "Pending";

            await _leaveService.CreateAsync(request);

            TempData["Success"] = "Leave request submitted.";
            return RedirectToAction("Dashboard", "Supervisor");
        }
    }
}
