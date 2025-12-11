// Data/AppDbContext.cs
using Leave_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Leave_Management_System.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Role
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.Name)
                .IsUnique();

            // User
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
            // In OnModelCreating
            modelBuilder.Entity<User>()
       .HasOne(u => u.Department)
       .WithMany(d => d.Users)
       .HasForeignKey(u => u.DepartmentId)
       .IsRequired(false)
       .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Supervisor)
                .WithMany()
                .HasForeignKey(u => u.SupervisorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // LeaveRequest
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(l => l.User)
                .WithMany(u => u.LeaveRequests)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LeaveRequest>()
                .HasOne(l => l.LeaveType)
                .WithMany()
                .HasForeignKey(l => l.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed minimal roles
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "Supervisor" },
                new Role { Id = 3, Name = "HOD" },
                new Role { Id = 4, Name = "Employee" }
            );

            modelBuilder.Entity<LeaveType>().HasData(
            new LeaveType { Id = 1, Name = "Annual", DefaultDays = 10, Code = "AL-2026", Description = "Regular Annual leave" },
            new LeaveType { Id = 2, Name = "Sick", DefaultDays = 15, Code = "SL-2026", Description = "Medical reasons" },
                  new LeaveType { Id = 3, Name = "Study", DefaultDays = 10, Code = "STUD-2026", Description = "Exam reasons" }
        );

            // ✅ Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "IT" },
                new Department { Id = 2, Name = "HR" },
                new Department { Id = 3, Name = "Finance" }
            );

            // ✅ Seed Default userService (fixed GUIDs, plain passwords, fixed dates)
            // Data/AppDbContext.cs (inside OnModelCreating)
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = "00000000-0000-0000-0000-000000000001",
                    EmployeeId = "ADM001",
                    FullName = "System Administrator",
                    Email = "admin@cutlms.com",
                    PhoneNumber = "+27737223733",
                    Password = "Admin@123",
                    IsActive = true,
                    RoleId = 1,
                    DepartmentId = null,
                    CreatedAt = new DateTime(2025, 01, 01),
                    UserName = "admin@cutlms.com",
                    NormalizedEmail = "ADMIN@CUTLMS.COM",
                    NormalizedUserName = "ADMIN@CUTLMS.COM"
                },
                new User
                {
                    Id = "00000000-0000-0000-0000-000000000002",
                    EmployeeId = "SUP001",
                    FullName = "Default Supervisor",
                    Email = "supervisor@cutlms.com",
                    PhoneNumber = "+27737223734",
                    Password = "Supervisor@123",
                    IsActive = true,
                    RoleId = 2,
                    DepartmentId = 2, // HR
                    CreatedAt = new DateTime(2025, 01, 01),
                    UserName = "supervisor@cutlms.com",
                    NormalizedEmail = "SUPERVISOR@CUTLMS.COM",
                    NormalizedUserName = "SUPERVISOR@CUTLMS.COM"
                },
                new User
                {
                    Id = "00000000-0000-0000-0000-000000000003",
                    EmployeeId = "HOD001",
                    FullName = "Default HOD",
                    Email = "hod@cutlms.com",
                    PhoneNumber = "+15392164727",
                    Password = "HOD@123",
                    IsActive = true,
                    RoleId = 3,
                    DepartmentId = 3, // Finance (adjust if needed)
                    CreatedAt = new DateTime(2025, 01, 01),
                    UserName = "hod@cutlms.com",
                    NormalizedEmail = "HOD@CUTLMS.COM",
                    NormalizedUserName = "HOD@CUTLMS.COM"
                },
                new User
                {
                    Id = "00000000-0000-0000-0000-000000000004",
                    EmployeeId = "EMP001",
                    FullName = "Default Employee",
                    Email = "Thapelosello715@gmail.com",
                    PhoneNumber = "+27737223733",
                    Password = "Employee@123",
                    IsActive = true,
                    RoleId = 4,
                    DepartmentId = 1, // IT (adjust if needed)
                    CreatedAt = new DateTime(2025, 01, 01),
                    UserName = "Thapelosello715@gmail.com",
                    NormalizedEmail = "THAPELOSELLO715@GMAIL.COM",
                    NormalizedUserName = "THAPELOSELLO715@GMAIL.COM"
                }
            
    // ... other seeded users with fixed Id strings
            );
        }
    }
}