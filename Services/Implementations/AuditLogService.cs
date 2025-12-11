

// Services/Implementations/AuditLogService.cs
using Leave_Management_System.Data;
using Leave_Management_System.Models;
using Leave_Management_System.Models.ViewModels;
using Leave_Management_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Leave_Management_System.Services.Implementations
{
    public class AuditLogService : IAuditLogService
    {
        private readonly AppDbContext _context;
        public AuditLogService(AppDbContext context) => _context = context;

        public async Task<List<AuditLog>> GetAllAsync() =>
            await _context.AuditLogs.OrderByDescending(a => a.Timestamp).ToListAsync();

        public async Task AddAsync(AuditLog log)
        {
            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<AuditLog>> GetRecentAsync(int count) =>
            await _context.AuditLogs
                .OrderByDescending(a => a.Timestamp)
                .Take(count)
                .ToListAsync();

        public async Task<List<AuditLogDto>> GetPagedAsync(int page, int pageSize) =>
            await _context.AuditLogs
                .OrderByDescending(a => a.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(a => new AuditLogDto
                {
                    Id = a.Id,
                    Action = a.Action,
                    Details = a.Details,
                    Timestamp = a.Timestamp,
                    PerformedByUserId = a.PerformedByUserId
                })
                .ToListAsync();

        public async Task<int> CountAsync() => await _context.AuditLogs.CountAsync();
    }
}