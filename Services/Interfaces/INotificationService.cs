
// Services/Interfaces/INotificationService.cs
using Leave_Management_System.Models;

namespace Leave_Management_System.Services.Interfaces
{
    public interface INotificationService
    {
        Task NotifyApprovalAsync(User user, LeaveRequest request, User? approver = null);
        Task NotifyRejectionAsync(User user, LeaveRequest request, User? approver = null);

        Task NotifySupervisorNewRequestAsync(User supervisor, LeaveRequest request); // new

    }
}
