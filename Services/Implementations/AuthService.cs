using System.Linq;
using System.Threading.Tasks;
using Leave_Management_System.Models;
using Leave_Management_System.Services.Interfaces;

namespace Leave_Management_System.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;

        public AuthService(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<bool> VerifyPasswordAsync(string userId, string password)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrEmpty(password))
                return false;

            // IUserService should implement VerifyPasswordAsync
            return await _userService.VerifyPasswordAsync(userId, password);
        }

        public async Task<(bool Succeeded, string[] Errors)> ChangePasswordAsync(string userId, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(userId)) return (false, new[] { "Invalid user id." });
            if (string.IsNullOrWhiteSpace(newPassword)) return (false, new[] { "New password is required." });

            // IUserService should implement ChangePasswordAsync
            return await _userService.ChangePasswordAsync(userId, newPassword);
        }
    }
}