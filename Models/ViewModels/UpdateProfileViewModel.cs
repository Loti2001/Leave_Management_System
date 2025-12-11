// Models/ViewModels/UpdateProfileViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace Leave_Management_System.Models.ViewModels
{
    public class UpdateProfileViewModel
    {
        [Required]
        [Display(Name = "Full name")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email address")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Employee ID")]
        public string EmployeeId { get; set; } = string.Empty;

        // Current password is required only when changing password; keep optional for profile edits
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string? CurrentPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "New password")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm new password")]
        [Compare("NewPassword", ErrorMessage = "The new password and confirmation do not match.")]
        public string? ConfirmPassword { get; set; }

        // Add Role if mapping expects it
        public string Role { get; set; } = string.Empty;

    }
}