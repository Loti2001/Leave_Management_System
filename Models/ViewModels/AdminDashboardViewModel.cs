
// Models/ViewModels/AdminDashboardViewModel.cs
using System.Collections.Generic;

namespace Leave_Management_System.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public List<User> Users { get; set; } = new();
        public List<LeaveRequest> LeaveRequests { get; set; } = new();
        public List<LeaveType> LeaveTypes { get; set; } = new();
        public List<AuditLog> RecentAuditLog { get; set; } = new();
        public int ActiveUsersCount { get; set; } = 0;

        public int TotalUsers { get; set; } = 0;
        public int TotalLeaveRequests { get; set; } = 0;

    }
}
