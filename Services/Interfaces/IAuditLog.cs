
// Services/Interfaces/IAuditLogService.cs
using Leave_Management_System.Models;
using Leave_Management_System.Models.ViewModels;

namespace Leave_Management_System.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task<List<AuditLog>> GetAllAsync();
        Task AddAsync(AuditLog log);
        Task<List<AuditLog>> GetRecentAsync(int count);
        Task<List<AuditLogDto>> GetPagedAsync(int page, int pageSize);
        Task<int> CountAsync();
    }
}
