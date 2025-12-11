
// Controllers/AdminController.cs
using Leave_Management_System.Models;
using Leave_Management_System.Models.ViewModels;
using Leave_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Leave_Management_System.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly ILeaveTypeService _leaveTypeService;
        private readonly IEmailService _emailService;
        private readonly IAuditLogService _auditLogService;

        public AdminController(
            IUserService userService,
            ILeaveTypeService leaveTypeService,
            IEmailService emailService,
            IAuditLogService auditLogService)
        {
            _userService = userService;
            _leaveTypeService = leaveTypeService;
            _emailService = emailService;
            _auditLogService = auditLogService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var users = await _userService.GetAllAsync();
            var leaveTypes = await _leaveTypeService.GetAllAsync();
            var recentLogs = await _auditLogService.GetRecentAsync(10);

            var vm = new AdminDashboardViewModel
            {
                Users = users,                         // ensure AdminDashboardViewModel has a Users property
                LeaveTypes = leaveTypes,
                RecentAuditLog = recentLogs,
                ActiveUsersCount = users.Count(u => u.IsActive)
            };


            return View(vm);
        }

        public async Task<IActionResult> ManageuserService()
        {
            var userService = await _userService.GetAllAsync();
            return View(userService);
        }

        [HttpGet]
        public IActionResult CreateUser() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(AdminCreateUserViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var newUser = new User
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                EmployeeId = model.EmployeeId,
                Password = model.Password,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                var created = await _userService.CreateAsync(newUser);
                await _userService.AddToRoleAsync(created, model.Role);

                var subject = "Welcome to Leave Management System";
                var body = $@"
                    Hi {model.FullName},<br/><br/>
                    Your account has been created successfully.<br/><br/>
                    <b>Login Credentials:</b><br/>
                    Email: {model.Email}<br/>
                    Password: {model.Password}<br/>
                    Role: {model.Role}<br/><br/>
                    Please change your password after first login.<br/><br/>
                    Regards,<br/>Leave Management System
                ";

                await _emailService.SendEmailAsync(model.Email, subject, body);

                TempData["Success"] = "User created successfully and login details sent via email.";
                return RedirectToAction(nameof(Dashboard));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();

            var vm = new AdminEditUserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                EmployeeId = user.EmployeeId,
                Email = user.Email,
                Role = user.Role?.Name ?? "Employee"
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(AdminEditUserViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userService.GetByIdAsync(model.Id);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.EmployeeId = model.EmployeeId;
            user.Email = model.Email;

            await _userService.AddToRoleAsync(user, model.Role);
            await _userService.UpdateAsync(user);

            TempData["Success"] = "User updated successfully.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _userService.DeleteAsync(id);
            TempData["Success"] = "User deleted successfully.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public IActionResult AddLeaveType() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddLeaveType(LeaveType type)
        {
            if (string.IsNullOrWhiteSpace(type.Code))
                type.Code = Guid.NewGuid().ToString().Substring(0, 5).ToUpper();

            await _leaveTypeService.AddAsync(type);

            TempData["Success"] = "Leave type added successfully.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteLeaveType(int id)
        {
            await _leaveTypeService.DeleteAsync(id);
            TempData["Success"] = "Leave type deleted successfully.";
            return RedirectToAction(nameof(Dashboard));
        }

        public async Task<IActionResult> AuditLog(int page = 1, int pageSize = 20)
        {
            var logs = await _auditLogService.GetPagedAsync(page, pageSize);
            var vm = new AuditLogViewModel
            {
                Logs = logs,
                CurrentPage = page,
                PageSize = pageSize,
                TotalCount = await _auditLogService.CountAsync()
            };
            return View(vm);
        }
    }
}
