using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Tests.Modules.IdentityAccessManagement.Services
{
    [TestFixture]
    public class RoleServiceTests
    {
        private AppDbContext _context;
        private RoleService _roleService;
        private Mock<IAuditLogService> _mockAuditLogService;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new AppDbContext(options);
            _mockAuditLogService = new Mock<IAuditLogService>();
            _roleService = new RoleService(_context, _mockAuditLogService.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

        [Test]
        public async Task GetRoleHierarchyAsync_ShouldWork()
        {
            var role = CreateRole("admin", 1);
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            var result = await _roleService.GetRoleHierarchyAsync();

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task CreateRoleAsync_ShouldWork()
        {
            var result = await _roleService.CreateRoleAsync("manager", "Manager Role", 2, null, 1);

            Assert.That(result.RoleName, Is.EqualTo("manager"));
            Assert.That(result.Level, Is.EqualTo(2));
        }

        [Test]
        public async Task GetRolePermissionsAsync_ShouldWork()
        {
            var role = CreateRole("admin", 1);
            var permission = CreatePermission("READ_USERS"); // Fixed: Now provides all required properties
            _context.Roles.Add(role);
            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            _context.RolePermissions.Add(new RolePermission { RoleId = role.RoleId, PermissionId = permission.PermissionId });
            await _context.SaveChangesAsync();

            var result = await _roleService.GetRolePermissionsAsync(role.RoleId);

            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task AssignPermissionToRoleAsync_ShouldWork()
        {
            var role = CreateRole("admin", 1);
            var permission = CreatePermission("WRITE_USERS"); // Fixed: Now provides all required properties
            _context.Roles.Add(role);
            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();

            var result = await _roleService.AssignPermissionToRoleAsync(role.RoleId, permission.PermissionId);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task AssignRoleToUserAsync_ShouldWork()
        {
            var user = CreateUser("test@example.com");
            var role = CreateRole("worker", 3);
            _context.Users.Add(user);
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            var result = await _roleService.AssignRoleToUserAsync(user.UserId, role.RoleId, "ADMIN");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task RemoveRoleFromUserAsync_ShouldWork()
        {
            var user = CreateUser("test@example.com");
            var role = CreateRole("worker", 3);
            _context.Users.Add(user);
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            _context.UserRoles.Add(new UserRole { UserId = user.UserId, RoleId = role.RoleId });
            await _context.SaveChangesAsync();

            var result = await _roleService.RemoveRoleFromUserAsync(user.UserId, role.RoleId);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task GetUsersInRoleAsync_ShouldWork()
        {
            var role = CreateRole("manager", 2);
            var user = CreateUser("manager@example.com");
            _context.Roles.Add(role);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _context.UserRoles.Add(new UserRole { UserId = user.UserId, RoleId = role.RoleId });
            await _context.SaveChangesAsync();

            var result = await _roleService.GetUsersInRoleAsync("manager");

            Assert.That(result.Count, Is.EqualTo(1));
        }

        private Role CreateRole(string name, int level) => new Role
        {
            RoleName = name,
            Description = $"{name} Role",
            Level = level,
            CanImpersonate = level <= 2,
            IsAutoAssignable = level >= 3
        };

        // Fixed Permission creation method - now includes all required properties
        private Permission CreatePermission(string name) => new Permission
        {
            Name = name,
            Description = $"{name} Permission",
            Action = "TestAction",           // Required property
            Category = "TestCategory",       // Required property
            Module = "TestModule",           // Required property
            ResourceType = "TestResource"    // Required property
        };

        private User CreateUser(string email) => new User
        {
            Email = email,
            FullName = "Test User",
            Phone = "1234567890",
            PasswordHash = "hashedpassword",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            HireDate = DateTime.UtcNow.AddDays(-365),
            PerformanceScore = 75,
            FailedLoginAttempts = 0,
            LastPasswordChangeAt = DateTime.UtcNow,
            LastPerformanceUpdate = DateTime.UtcNow
        };
    }
}
