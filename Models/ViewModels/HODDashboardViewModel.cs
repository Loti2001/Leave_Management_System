// Models/ViewModels/HODDashboardViewModel.cs
using System.Collections.Generic;

namespace Leave_Management_System.Models.ViewModels
{
    public class HODDashboardViewModel
    {
        // HOD profile shown in the header
        public UserProfileViewModel Profile { get; set; } = new();

        // Summary cards
        public int TotalEmployees { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }

        // Requests for the HOD's department (list of leave request DTOs)
        public List<DepartmentLeaveRequestViewModel> DepartmentLeaveRequests { get; set; } = new();

        // Optional: quick metrics for the department
        public int TotalDepartmentRequests => DepartmentLeaveRequests?.Count ?? 0;
        public int DepartmentPending => DepartmentLeaveRequests?.FindAll(r => r.Status?.ToLower().Contains("pending") == true).Count ?? 0;
        public int DepartmentApproved => DepartmentLeaveRequests?.FindAll(r => r.Status?.ToLower().Contains("approved") == true).Count ?? 0;
        public int DepartmentRejected => DepartmentLeaveRequests?.FindAll(r => r.Status?.ToLower().Contains("rejected") == true).Count ?? 0;

        public int TotalPending { get; internal set; }
        public int TotalApproved { get; internal set; }
        public int TotalRejected { get; internal set; }
    }
}