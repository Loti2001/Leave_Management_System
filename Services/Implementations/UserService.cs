// Services/Implementations/UserService.cs
using Leave_Management_System.Data;
using Leave_Management_System.Models;
using Leave_Management_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Leave_Management_System.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<User> CreateAsync(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;

            return await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Department)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;

            return await _context.Users
                .Include(u => u.Role)
                .Include(u => u.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task UpdateAsync(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return;

            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<int> GetDepartmentEmployeeCountAsync(int? departmentId)
        {
            if (departmentId <= 0) return 0;

            return await _context.Users
                .AsNoTracking()
                .CountAsync(u => u.DepartmentId == departmentId && u.IsActive);
        }

        public async Task<int> GetActiveUsersCountAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .CountAsync(u => u.IsActive);
        }

        public async Task AddToRoleAsync(User user, string roleName)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));
            if (string.IsNullOrWhiteSpace(roleName)) throw new ArgumentNullException(nameof(roleName));

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
            if (role == null) throw new InvalidOperationException($"Role '{roleName}' does not exist.");

            user.RoleId = role.Id;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetUserAsync(ClaimsPrincipal principal)
        {
            if (principal == null) return null;

            var id = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(id)) return null;

            return await GetByIdAsync(id);
        }

        public async Task<(bool Succeeded, string[] Errors)> UpdateProfileAsync(User user)
        {
            if (user == null) return (false, new[] { "User is null." });

            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Id == user.Id);
            if (existing == null) return (false, new[] { "User not found." });

            if (!string.Equals(existing.Email, user.Email, StringComparison.OrdinalIgnoreCase))
            {
                var emailOwner = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Email == user.Email);
                if (emailOwner != null && emailOwner.Id != user.Id)
                    return (false, new[] { "Email is already in use by another account." });
            }

            existing.FullName = user.FullName;
            existing.Email = user.Email;
            existing.UserName = user.Email;

            try
            {
                _context.Users.Update(existing);
                await _context.SaveChangesAsync();
                return (true, Array.Empty<string>());
            }
            catch (DbUpdateException ex)
            {
                return (false, new[] { ex.Message });
            }
        }

        // Plain-text password verification (insecure)
        public async Task<bool> VerifyPasswordAsync(string userId, string password)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrEmpty(password))
                return false;

            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return false;

            // Compare plain-text password directly
            return string.Equals(user.Password, password, StringComparison.Ordinal);
        }

        // Plain-text password change (insecure)
        public async Task<(bool Succeeded, string[] Errors)> ChangePasswordAsync(string userId, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(userId)) return (false, new[] { "Invalid user id." });
            if (string.IsNullOrWhiteSpace(newPassword)) return (false, new[] { "New password is required." });

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return (false, new[] { "User not found." });

            try
            {
                // Store plain-text password
                user.Password = newPassword;

                _context.Users.Update(user);
                await _context.SaveChangesAsync();
                return (true, Array.Empty<string>());
            }
            catch (Exception ex)
            {
                return (false, new[] { ex.Message });
            }
        }

        public async Task<User?> GetSupervisorForUserAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            // Load the user and any supervisor reference
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return null;

            // 1) If the user record stores SupervisorId, return that user
            if (!string.IsNullOrWhiteSpace(user.SupervisorId))
            {
                var sup = await _context.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == user.SupervisorId);
                if (sup != null) return sup;
            }

            // 2) Optional: if you have a Supervisor navigation property on User
            // var supNav = await _context.Users.Include(u => u.Supervisor).FirstOrDefaultAsync(u => u.Id == userId);
            // if (supNav?.Supervisor != null) return supNav.Supervisor;

            // 3) Fallback: find a user in the same department with Supervisor role
            if (user.DepartmentId.HasValue && user.DepartmentId.Value > 0)
            {
                var deptSupervisor = await _context.Users
                    .AsNoTracking()
                    .Include(u => u.Role)
                    .FirstOrDefaultAsync(u =>
                        u.DepartmentId == user.DepartmentId &&
                        u.Role != null &&
                        u.Role.Name == "Supervisor");

                if (deptSupervisor != null)
                    return deptSupervisor;
            }

            // 4) Last resort: return any user with Supervisor role
            var anySupervisor = await _context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Role != null && u.Role.Name == "Supervisor");

            return anySupervisor;
        }
    }
}