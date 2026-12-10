using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Tests.Modules.IdentityAccessManagement.Services
{
    [TestFixture]
    public class AuditLogServiceTests
    {
        private AppDbContext _context;
        private AuditLogService _auditLogService;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new AppDbContext(options);
            _auditLogService = new AuditLogService(_context);
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

        [Test]
        public async Task LogActionAsync_WithValidData_ShouldCreateAuditLog()
        {
            // Arrange
            var userId = 1;
            var action = "Test Action";

            // Act
            await _auditLogService.LogActionAsync(userId, action);

            // Assert
            var auditLog = await _context.AuditLogs.FirstOrDefaultAsync();
            Assert.That(auditLog, Is.Not.Null);
            Assert.That(auditLog.UserId, Is.EqualTo(userId));
            Assert.That(auditLog.Action, Is.EqualTo(action));
            Assert.That((DateTime.UtcNow - auditLog.Timestamp).TotalSeconds, Is.LessThan(5));
        }

        [Test]
        public async Task LogActionAsync_WithDetails_ShouldCombineActionAndDetails()
        {
            // Arrange
            var userId = 1;
            var action = "Update";
            var details = "Profile changed";

            // Act
            await _auditLogService.LogActionAsync(userId, action, details);

            // Assert
            var auditLog = await _context.AuditLogs.FirstOrDefaultAsync();
            Assert.That(auditLog, Is.Not.Null);
            Assert.That(auditLog.Action, Is.EqualTo($"{action}: {details}"));
        }

        [Test]
        public async Task LogActionAsync_WithNullDetails_ShouldUseActionOnly()
        {
            // Arrange
            var userId = 1;
            var action = "Login";

            // Act
            await _auditLogService.LogActionAsync(userId, action, null);

            // Assert
            var auditLog = await _context.AuditLogs.FirstOrDefaultAsync();
            Assert.That(auditLog, Is.Not.Null);
            Assert.That(auditLog.Action, Is.EqualTo(action));
        }

        [TestCase(0, "Test Action")]
        [TestCase(-1, "Test Action")]
        [TestCase(999, "Another Action")]
        public async Task LogActionAsync_WithVariousUserIds_ShouldCreateAuditLog(int userId, string action)
        {
            // Arrange & Act
            await _auditLogService.LogActionAsync(userId, action);

            // Assert
            var auditLog = await _context.AuditLogs.FirstOrDefaultAsync(x => x.UserId == userId);
            Assert.That(auditLog, Is.Not.Null);
            Assert.That(auditLog.UserId, Is.EqualTo(userId));
            Assert.That(auditLog.Action, Is.EqualTo(action));
        }
    }
}
