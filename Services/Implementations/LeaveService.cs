// Services/Implementations/LeaveService.cs
using Leave_Management_System.Data;
using Leave_Management_System.Models;
using Leave_Management_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Leave_Management_System.Services.Implementations
{
    public class LeaveService : ILeaveService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _audit;

        public LeaveService(AppDbContext context, IAuditLogService audit)
        {
            _context = context;
            _audit = audit;
        }


        public async Task<List<LeaveRequest>> GetSupervisorApprovedPendingForDepartmentAsync(int? departmentId)
        {
            // Adjust the filter to match how you mark "approved by supervisor" in your app.
            // Common patterns:
            // - Status == "PendingHOD" (preferred)
            // - Status == "Pending" && SupervisorId != null (fallback)
            // - A boolean flag like SupervisorApproved == true

            var query = _context.LeaveRequests
                .AsNoTracking()
                .Include(l => l.User)
                .Include(l => l.LeaveType)
                .Include(l => l.User.Department)
                .Include(l => l.User.Role);

            if (departmentId.HasValue)
            {
                // Example: prefer explicit status "PendingHOD" if you use it
                var list = await query
                    .Where(l => l.User.DepartmentId == departmentId.Value &&
                                (l.Status == "PendingHOD" || (l.Status == "Pending" && l.SupervisorId != null)))
                    .OrderByDescending(l => l.StartDate)
                    .ToListAsync();

                return list;
            }
            else
            {
                var list = await query
                    .Where(l => (l.Status == "PendingHOD" || (l.Status == "Pending" && l.SupervisorId != null)))
                    .OrderByDescending(l => l.StartDate)
                    .ToListAsync();

                return list;
            }
        }


        public async Task<LeaveRequest> CreateAsync(LeaveRequest request)
        {
            // If EmployeeId not provided, try to populate from User navigation property
            if (string.IsNullOrWhiteSpace(request.EmployeeId) && request.User != null)
            {
                request.EmployeeId = request.User.EmployeeId ?? string.Empty;
            }

            _context.LeaveRequests.Add(request);
            await _context.SaveChangesAsync();

            await _audit.AddAsync(new AuditLog
            {
                Action = "LeaveRequest.Create",
                Details = $"User {request.UserId} requested {request.Title} ({request.StartDate:yyyy-MM-dd} to {request.EndDate:yyyy-MM-dd})",
                PerformedByUserId = request.UserId
            });

            return request;
        }

        public async Task<List<LeaveRequest>> GetPendingForSupervisorAsync(string supervisorId) =>
           await _context.LeaveRequests
        .Where(l => l.SupervisorId == supervisorId && l.Status == "Pending")
        .Include(l => l.User)      // Email, PhoneNumber, FullName
        .Include(l => l.LeaveType) // Name, Code
        .OrderByDescending(l => l.StartDate)
        .ToListAsync();


        public async Task<LeaveRequest?> GetByIdAsync(int id)
        {
            if (id <= 0) return null;

            return await _context.LeaveRequests
                .AsNoTracking()
                .Include(l => l.User)       // includes recipient (Email, PhoneNumber, FullName)
                .Include(l => l.LeaveType)  // includes leave type name/code
                .FirstOrDefaultAsync(l => l.Id == id);
        }


        public async Task ApproveAsync(int requestId, string approverId, string feedback)
        {
            var req = await _context.LeaveRequests.Include(l => l.User).FirstOrDefaultAsync(l => l.Id == requestId);
            if (req == null) throw new InvalidOperationException("Leave request not found.");

            req.Status = "PeningHOD";
            req.ApprovedAt = DateTime.UtcNow;
            req.ApprovedByUserId = approverId;

            _context.LeaveRequests.Update(req);
            await _context.SaveChangesAsync();

            await _audit.AddAsync(new AuditLog
            {
                Action = "LeaveRequest.Approve",
                Details = $"Request {req.Id} approved by {approverId}",
                PerformedByUserId = approverId
            });
        }

        public async Task RejectAsync(int requestId, string approverId, string feedback)
        {
            var req = await _context.LeaveRequests.Include(l => l.User).FirstOrDefaultAsync(l => l.Id == requestId);
            if (req == null) throw new InvalidOperationException("Leave request not found.");

            req.Status = "Rejected";
            req.ApprovedAt = DateTime.UtcNow;
            req.ApprovedByUserId = approverId;

            _context.LeaveRequests.Update(req);
            await _context.SaveChangesAsync();

            await _audit.AddAsync(new AuditLog
            {
                Action = "LeaveRequest.Reject",
                Details = $"Request {req.Id} rejected by {approverId}",
                PerformedByUserId = approverId
            });
        }

        public async Task<List<LeaveRequest>> GetByUserAsync(string userId) =>
            await _context.LeaveRequests
                .Include(l => l.LeaveType)
                .Where(l => l.UserId == userId)
                .ToListAsync();
    }
}