
// Models/ViewModels/DepartmentLeaveRequestViewModel.cs
using System;

namespace Leave_Management_System.Models.ViewModels
{
    public class DepartmentLeaveRequestViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string LeaveTypeName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty; // reason/summary
        public DateTime StartDate { get; set; } 
        public DateTime EndDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string? Feedback { get; set; }= string.Empty;
    }
}