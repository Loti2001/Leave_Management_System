// Models/LeaveType.cs
namespace Leave_Management_System.Models
{
    public class LeaveType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; }
        public int DefaultDays { get; set; }
    }
}
