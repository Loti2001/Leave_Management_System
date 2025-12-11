// Models/ViewModels/LeaveBalanceViewModel.cs
namespace Leave_Management_System.Models.ViewModels
{
    public class LeaveBalanceViewModel
    {
        public int EntitledDays { get; set; }
        public int UsedDays { get; set; }
        public int RemainingDays { get; set; }
    }
}