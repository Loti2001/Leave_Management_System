
// Services/Interfaces/ILeaveTypeService.cs
using Leave_Management_System.Models;

namespace Leave_Management_System.Services.Interfaces
{
    public interface ILeaveTypeService
    {
        Task<List<LeaveType>> GetAllAsync();
        Task AddAsync(LeaveType type);
        Task DeleteAsync(int id);
        Task<LeaveType?> GetByIdAsync(int id);
    }
}
