// Models/LeaveRequest.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace Leave_Management_System.Models
{
    public class LeaveRequest
    {
      
        public int Id { get; set; }
        [Required]

        public string FullName { get; set; }

        // FK to User

        public string UserId { get; set; } = string.Empty;
        public User? User { get; set; }


        // Mirror employee identifier for quick display / reporting
        [Required]
        public string EmployeeId { get; set; } = string.Empty;

        public int? LeaveTypeId { get; set; }
        public LeaveType? LeaveType { get; set; }
        public string LeaveTypeName { get; set; } = string.Empty;
        [Required]
        public string Title { get; set; } = string.Empty;
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        public DateTime CreatedAt { get; set; }

        // "Pending", "Approved", "Rejected"
        public string Status { get; set; } = "Pending";

        public DateTime  ApprovedAt { get; set; }
        public string? ApprovedByUserId { get; set; }
        [Required]
        public string Feedback { get; internal set; }
        public string SupervisorId { get; internal set; }
      
    }
}
