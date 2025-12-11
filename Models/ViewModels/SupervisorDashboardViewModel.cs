// Models/ViewModels/SupervisorDashboardViewModel.cs
using System.Collections.Generic;

namespace Leave_Management_System.Models.ViewModels
{
    public class SupervisorDashboardViewModel
    {
        public List<LeaveRequestViewModel> PendingRequests { get; set; } = new();
    }
}
