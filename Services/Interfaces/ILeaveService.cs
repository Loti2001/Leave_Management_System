// Services/Interfaces/ILeaveService.cs
using Leave_Management_System.Models;

namespace Leave_Management_System.Services.Interfaces
{
    public interface ILeaveService
    {
        Task<LeaveRequest?> GetByIdAsync(int id);
        Task<LeaveRequest> CreateAsync(LeaveRequest request);
        Task<List<LeaveRequest>> GetPendingForSupervisorAsync(string supervisorId);
        Task ApproveAsync(int requestId, string approverId, string feedback);
        Task RejectAsync(int requestId, string approverId, string feedback);
        Task<List<LeaveRequest>> GetByUserAsync(string userId);
        // New: requests that were approved by supervisors and now await HOD approval for a department
        Task<List<LeaveRequest>> GetSupervisorApprovedPendingForDepartmentAsync(int? departmentId);

    }
}
