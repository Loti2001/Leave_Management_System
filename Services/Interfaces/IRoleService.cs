// Services/Interfaces/IRoleService.cs
using Leave_Management_System.Models;

namespace Leave_Management_System.Services.Interfaces
{
    public interface IRoleService
    {
        Task<Role?> GetByNameAsync(string roleName);
        Task<List<Role>> GetAllAsync();
    }
}
