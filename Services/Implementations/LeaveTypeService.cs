

// Services/Implementations/LeaveTypeService.cs
using Leave_Management_System.Data;
using Leave_Management_System.Models;
using Leave_Management_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Leave_Management_System.Services.Implementations
{
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly AppDbContext _context;
        public LeaveTypeService(AppDbContext context) => _context = context;

        public async Task<List<LeaveType>> GetAllAsync() =>
            await _context.LeaveTypes.ToListAsync();

        public async Task AddAsync(LeaveType type)
        {
            _context.LeaveTypes.Add(type);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var type = await _context.LeaveTypes.FindAsync(id);
            if (type != null)
            {
                _context.LeaveTypes.Remove(type);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<LeaveType?> GetByIdAsync(int id) =>
            await _context.LeaveTypes.FindAsync(id);
    }
}
