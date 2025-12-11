// Models/ViewModels/AuditLogDto.cs
using System;

namespace Leave_Management_System.Models.ViewModels
{
    public class AuditLogDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string? PerformedByUserId { get; set; } = null;
    }
}
