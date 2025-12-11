// Models/ViewModels/EmployeeDashboardViewModel.cs
using System.Collections.Generic;

namespace Leave_Management_System.Models.ViewModels
{
    public class EmployeeDashboardViewModel
    {
        public List<LeaveRequestViewModel> MyRequests { get; set; } = new();
        // ✅ Leave balance block
        public LeaveBalanceViewModel LeaveBalance { get; set; } = new();
        // ✅ Optional: per-type balances (e.g., Annual, Sick, Study)
        public Dictionary<string, int> LeaveBalancesByType { get; set; } = new();
        public string CurrentLeaveStatus { get; set; } = "No current leave";

        // ✅ Optional: next upcoming approved leave details
        public LeaveRequestViewModel? NextUpcomingLeave { get; set; } = null;

        // Optional quick stats for UI badges
        public int PendingCount { get; set; } = int.MaxValue;
        public int ApprovedCount { get; set; } = int.MaxValue;
        public int RejectedCount { get; set; } = int.MaxValue;
    }
}