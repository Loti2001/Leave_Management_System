// Controllers/AccountController.cs
using Leave_Management_System.Models.ViewModels;
using Leave_Management_System.Services.Implementations;
using Leave_Management_System.Services.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Leave_Management_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roles;
        private readonly IAuthService _authService;

        public AccountController(IUserService userService, IRoleService roles , IAuthService authService)
        {
            _userService = userService;
            _roles = roles;
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userService.GetByEmailAsync(model.Email);
            if (user == null || !user.IsActive || user.Password != model.Password)
            {
                ModelState.AddModelError("", "Invalid credentials or inactive account.");
                return View(model);
            }



            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
              new Claim(ClaimTypes.Role, user.Role?.Name ?? "Employee")

            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            // ✅ Redirect based on role
            return user.Role?.Name switch
            {
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                "Supervisor" => RedirectToAction("Dashboard", "Supervisor"),
                "HOD" => RedirectToAction("Dashboard", "HOD"),
                "Employee" => RedirectToAction("Dashboard", "Employee"), // or EmployeeController if you add one
                _ => RedirectToAction("Login", "Account")
            };


        }

        // GET: /Profile
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
                return NotFound();

            var vm = new ProfileViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                EmployeeId = user.EmployeeId ?? string.Empty,
                Role = user.Role ?.Name?? string.Empty,
                CreatedAt = user.CreatedAt,
                DepartmentName = user.Department?.Name ?? string.Empty
            };

            return View(vm);
        }

        // GET: /Profile/UpdateProfile
        [HttpGet]
        public async Task<IActionResult> UpdateProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
                return NotFound();

            var vm = new UpdateProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                EmployeeId = user.EmployeeId ?? string.Empty
            };

            return View(vm);
        }

        // POST: /Profile/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UpdateProfileViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
                return NotFound();

            // Update basic profile fields
            user.FullName = model.FullName;
            user.Email = model.Email;
            // EmployeeId is readonly in the view; do not overwrite unless allowed

            var updateResult = await _userService.UpdateProfileAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var err in updateResult.Errors)
                    ModelState.AddModelError(string.Empty, err);
                return View(model);
            }

            // If user requested a password change, handle it
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                // Verify current password if provided
                if (string.IsNullOrWhiteSpace(model.CurrentPassword))
                {
                    ModelState.AddModelError(nameof(model.CurrentPassword), "Current password is required to change password.");
                    return View(model);
                }

                var verify = await _authService.VerifyPasswordAsync(userId, model.CurrentPassword);
                if (!verify)
                {
                    ModelState.AddModelError(nameof(model.CurrentPassword), "Current password is incorrect.");
                    return View(model);
                }

                var changeResult = await _authService.ChangePasswordAsync(userId, model.NewPassword);
                if (!changeResult.Succeeded)
                {
                    foreach (var err in changeResult.Errors)
                        ModelState.AddModelError(string.Empty, err);
                    return View(model);
                }

                TempData["Success"] = "Profile updated and password changed successfully.";
            }
            else
            {
                TempData["Success"] = "Profile updated successfully.";
            }

            return RedirectToAction(nameof(Profile));
        }


        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        public IActionResult AccessDenied() => View();
    }
}
