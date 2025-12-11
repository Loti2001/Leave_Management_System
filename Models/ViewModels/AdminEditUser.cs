// Models/ViewModels/AdminEditUserViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace Leave_Management_System.Models.ViewModels
{
    public class AdminEditUserViewModel
    {
        [Required]
        public string Id { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string EmployeeId { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;
    }
}
