// Models/ViewModels/AuditLogViewModel.cs
using System.Collections.Generic;

namespace Leave_Management_System.Models.ViewModels
{
    public class AuditLogViewModel
    {
        public List<AuditLogDto> Logs { get; set; } = new();
        public int CurrentPage { get; set; } = 0;
        public int PageSize { get; set; } = 0;
        public int TotalCount { get; set; } = 0;
    }
}
