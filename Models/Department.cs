// Models/Department.cs
namespace Leave_Management_System.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        // Add this navigation property
        public ICollection<User> Users { get; set; } = new List<User>();

    }
}
