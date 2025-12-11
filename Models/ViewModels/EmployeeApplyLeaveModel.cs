// Models/ViewModels/EmployeeApplyLeaveViewModel.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace Leave_Management_System.Models.ViewModels
{
    public class EmployeeApplyLeaveViewModel
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Leave type")]
        public string LeaveType { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Employee ID")]
        public string EmployeeId { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Start date")]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "End date")]
        public DateTime EndDate { get; set; }
        [Required]
        [Display(Name ="Full Name")]
        public string FullName { get;  set; }
        public int? LeaveTypeId { get; internal set; }
    }
}