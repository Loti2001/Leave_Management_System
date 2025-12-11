// Models/ViewModels/MyLeaveRequestsViewModel.cs
using System.Collections.Generic;

namespace Leave_Management_System.Models.ViewModels
{
    public class MyLeaveRequestsViewModel
    {
        public List<LeaveRequestViewModel> Pending { get; set; } = new();
        public List<LeaveRequestViewModel> Approved { get; set; } = new();
        public List<LeaveRequestViewModel> Rejected { get; set; } = new();
    }
}