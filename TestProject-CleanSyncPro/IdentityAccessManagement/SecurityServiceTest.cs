using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Security;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Tests.Modules.IdentityAccessManagement.Services
{
    [TestFixture]
    public class SecurityServiceTests
    {
        private AppDbContext _context;
        private SecurityService _securityService;
        private Mock<IAuditLogService> _mockAuditLogService;
        private Mock<IConfiguration> _mockConfiguration;
        private Mock<HttpClient> _mockHttpClient;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new AppDbContext(options);

            _mockAuditLogService = new Mock<IAuditLogService>();
            _mockConfiguration = new Mock<IConfiguration>();
            _mockHttpClient = new Mock<HttpClient>();

            _securityService = new SecurityService(_context, _mockAuditLogService.Object,
                _mockConfiguration.Object, _mockHttpClient.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

        [Test]
        public async Task IsPasswordReusedAsync_WithNewPassword_ShouldReturnFalse()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _securityService.IsPasswordReusedAsync(user.UserId, "NewPassword123!");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task IsPasswordReusedAsync_WithReusedPassword_ShouldReturnTrue()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var oldPasswordHash = PasswordHasher.HashPassword("OldPassword123!");
            var passwordHistory = new PasswordHistory
            {
                UserId = user.UserId,
                PasswordHash = oldPasswordHash,
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            };
            _context.PasswordHistories.Add(passwordHistory);
            await _context.SaveChangesAsync();

            var result = await _securityService.IsPasswordReusedAsync(user.UserId, "OldPassword123!");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task ChangePasswordAsync_WithValidData_ShouldUpdatePassword()
        {
            var user = CreateUser("test@example.com");
            user.PasswordHash = PasswordHasher.HashPassword("CurrentPassword123!");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _securityService.ChangePasswordAsync(user.UserId, "CurrentPassword123!", "NewPassword123!");

            Assert.That(result, Is.True);
            var updatedUser = await _context.Users.FindAsync(user.UserId);
            Assert.That(updatedUser.LastPasswordChangeAt, Is.Not.Null);
        }

        [Test]
        public async Task IsPasswordBreachedAsync_WithCommonPassword_ShouldReturnTrue()
        {
            var result = await _securityService.IsPasswordBreachedAsync("password");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task IsPasswordBreachedAsync_WithUniquePassword_ShouldReturnFalse()
        {
            var result = await _securityService.IsPasswordBreachedAsync("UniquePassword987#@!");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task SetSecurityQuestionAsync_ShouldSetQuestion()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _securityService.SetSecurityQuestionAsync(user.UserId, "What is your pet's name?", "Fluffy");

            Assert.That(result, Is.True);
            var updatedUser = await _context.Users.FindAsync(user.UserId);
            Assert.That(updatedUser.SecurityQuestion, Is.EqualTo("What is your pet's name?"));
            Assert.That(updatedUser.SecurityAnswerHash, Is.Not.Null);
        }

        [Test]
        public async Task VerifySecurityAnswerAsync_WithCorrectAnswer_ShouldReturnTrue()
        {
            var user = CreateUser("test@example.com");
            user.SecurityQuestion = "What is your pet's name?";
            user.SecurityAnswerHash = PasswordHasher.HashPassword("fluffy");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _securityService.VerifySecurityAnswerAsync(user.UserId, "Fluffy");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task LockAccountAsync_ShouldLockAccount()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _securityService.LockAccountAsync(user.UserId, "Security violation", 30);

            Assert.That(result, Is.True);
            var updatedUser = await _context.Users.FindAsync(user.UserId);
            Assert.That(updatedUser.LockedUntil, Is.Not.Null);
            Assert.That(updatedUser.FailedLoginAttempts, Is.EqualTo(0));
        }

        [Test]
        public async Task HandleFailedLoginAttemptAsync_ShouldIncrementAttempts()
        {
            var user = CreateUser("test@example.com");
            user.FailedLoginAttempts = 2;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _securityService.HandleFailedLoginAttemptAsync(user.UserId);

            var updatedUser = await _context.Users.FindAsync(user.UserId);
            Assert.That(updatedUser.FailedLoginAttempts, Is.EqualTo(3));
        }

        [Test]
        public async Task InitiateSecurityLockdownAsync_ShouldCreateAlert()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _securityService.InitiateSecurityLockdownAsync(user.UserId, "Suspicious activity");

            Assert.That(result, Is.True);
            var alert = await _context.SecurityAlerts.FirstOrDefaultAsync(sa => sa.UserId == user.UserId);
            Assert.That(alert, Is.Not.Null);
            Assert.That(alert.AlertType, Is.EqualTo("SECURITY_LOCKDOWN"));
        }

        //[Test]
        //public async Task AcquireDistributedLockAsync_WithNewLock_ShouldReturnTrue()
        //{
        //    var result = await _securityService.AcquireDistributedLockAsync("TestLock", "Resource123", 5);

        //    Assert.That(result, Is.True);
        //    var distributedLock = await _context.DistributedLocks.FirstOrDefaultAsync(dl => dl.ResourceId == "Resource123");
        //    Assert.That(distributedLock, Is.Not.Null);
        //}

        [Test]
        public async Task RotateJwtSecretAsync_ShouldReturnNewSecret()
        {
            var result = await _securityService.RotateJwtSecretAsync();

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Length, Is.GreaterThan(0));
        }

        [Test]
        public async Task RotateBackupCodesAsync_ShouldGenerateNewCodes()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _securityService.RotateBackupCodesAsync(user.UserId);

            Assert.That(result, Is.True);
            var backupCodes = await _context.BackupCodes.Where(bc => bc.UserId == user.UserId).ToListAsync();
            Assert.That(backupCodes.Count, Is.EqualTo(8));
        }

        [Test]
        public async Task CleanupExpiredLocksAsync_ShouldRemoveExpiredLocks()
        {
            var expiredLock = new DistributedLock
            {
                LockName = "ExpiredLock_Resource1",
                ResourceId = "Resource1",
                OwnerId = "TestOwner",
                AcquiredAt = DateTime.UtcNow.AddHours(-2),
                ExpiresAt = DateTime.UtcNow.AddHours(-1),
                Operation = "Test Operation"
            };
            _context.DistributedLocks.Add(expiredLock);
            await _context.SaveChangesAsync();

            await _securityService.CleanupExpiredLocksAsync();

            var remainingLocks = await _context.DistributedLocks.CountAsync();
            Assert.That(remainingLocks, Is.EqualTo(0));
        }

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
