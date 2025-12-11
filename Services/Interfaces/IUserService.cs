// Services/Interfaces/IuserService.cs
using Leave_Management_System.Models;
using System.Security.Claims;

namespace Leave_Management_System.Services.Interfaces
{
    public interface IUserService
    {
        Task<int> GetDepartmentEmployeeCountAsync(int? departmentId);
        // other members...
        Task<(bool Succeeded, string[] Errors)> UpdateProfileAsync(User user);

        Task<User> CreateAsync(User user);
        Task<User?> GetByIdAsync(string id);
        Task<List<User>> GetAllAsync();
        Task<User?> GetByEmailAsync(string email);
        Task UpdateAsync(User user);
        Task DeleteAsync(string id);
        Task AddToRoleAsync(User user, string roleName);
        Task<User?> GetUserAsync(ClaimsPrincipal principal);
        Task<int> GetActiveUsersCountAsync();

        Task<bool> VerifyPasswordAsync(string userId, string password);
        Task<(bool Succeeded, string[] Errors)> ChangePasswordAsync(string userId, string newPassword);
        Task<User?> GetSupervisorForUserAsync(string userId);
    }
}
