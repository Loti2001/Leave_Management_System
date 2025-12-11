// Services/Interfaces/IAuthService.cs
using System.Threading.Tasks;

namespace Leave_Management_System.Services.Interfaces {
    public interface IAuthService
    {
        Task<bool> VerifyPasswordAsync(string userId, string password);
        Task<(bool Succeeded, string[] Errors)> ChangePasswordAsync(string userId, string newPassword);
    }
}
