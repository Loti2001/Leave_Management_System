using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Leave_Management_System.Models
{
    public class User
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required, MaxLength(50)]
        public string EmployeeId { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [Phone, MaxLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;   // ✅ For SMS notifications

        [Required, DataType(DataType.Password)]

        public string Password { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 🔑 Role relationship
        public int RoleId { get; set; }
        public Role? Role { get; set; }

        // 🔄 One User → Many LeaveRequests
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();

        // ✅ Supervisor relationship
        public string? SupervisorId { get; set; }
        public User? Supervisor { get; set; }


        // ✅ Department relationship
        // FK (make nullable if you want ON DELETE SET NULL)
     
        public int? DepartmentId { get; set; }       // or `int` if non-nullable
        public Department? Department { get; set; }

    
        public string UserName { get; set; } = string.Empty;
      
        public string NormalizedEmail { get; set; } = string.Empty;
      
        public string NormalizedUserName { get; set; } = string.Empty;
    }
}