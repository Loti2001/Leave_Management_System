// Models/ViewModels/LeaveRequestViewModel.cs
using System;

namespace Leave_Management_System.Models.ViewModels
{
    public class LeaveRequestViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string LeaveTypeName { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        // Add these if mapping expects them
        public string Feedback { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public string EmployeeId { get; set; } = string.Empty;
        public string PhoneNumbber { get; internal set; }
        public string PhoneNumber { get; internal set; }
        public DateTime CreatedAt { get; internal set; }
    }
}
