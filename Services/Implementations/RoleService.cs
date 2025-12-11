

// Services/Implementations/RoleService.cs
using Leave_Management_System.Data;
using Leave_Management_System.Models;
using Leave_Management_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Leave_Management_System.Services.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _context;
        public RoleService(AppDbContext context) => _context = context;

        public async Task<Role?> GetByNameAsync(string roleName) =>
            await _context.Roles.FirstOrDefaultAsync(r => r.Name == roleName);

        public async Task<List<Role>> GetAllAsync() => await _context.Roles.ToListAsync();
    }
}