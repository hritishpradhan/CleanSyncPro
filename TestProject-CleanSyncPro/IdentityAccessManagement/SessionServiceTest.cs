using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Tests.Modules.IdentityAccessManagement.Services
{
    [TestFixture]
    public class SessionServiceTests
    {
        private AppDbContext _context;
        private SessionService _sessionService;
        private Mock<IAuditLogService> _mockAuditLogService;
        private Mock<HttpClient> _mockHttpClient;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new AppDbContext(options);

            _mockAuditLogService = new Mock<IAuditLogService>();
            _mockHttpClient = new Mock<HttpClient>();

            _sessionService = new SessionService(_context, _mockAuditLogService.Object, _mockHttpClient.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

        [Test]
        public async Task GetActiveSessionsAsync_ShouldReturnActiveSessions()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var activeSession = CreateSession(user.UserId, "active-token", false);
            var revokedSession = CreateSession(user.UserId, "revoked-token", true);

            _context.Sessions.AddRange(activeSession, revokedSession);
            await _context.SaveChangesAsync();

            var result = await _sessionService.GetActiveSessionsAsync(user.UserId);

            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result.First().Token, Is.EqualTo("active-token"));
        }

        [Test]
        public async Task CreateSessionAsync_ShouldCreateSession()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var session = CreateSession(user.UserId, "new-token", false);

            var result = await _sessionService.CreateSessionAsync(session);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Token, Is.EqualTo("new-token"));
        }

        [Test]
        public async Task RevokeSessionAsync_ShouldRevokeSession()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var session = CreateSession(user.UserId, "revoke-token", false);
            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            var result = await _sessionService.RevokeSessionAsync(user.UserId, session.SessionId);

            Assert.That(result, Is.True);
            var revokedSession = await _context.Sessions.FindAsync(session.SessionId);
            Assert.That(revokedSession.IsRevoked, Is.True);
        }

        [Test]
        public async Task GetActiveSessionCountAsync_ShouldReturnCount()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var sessions = new[]
            {
                CreateSession(user.UserId, "token1", false),
                CreateSession(user.UserId, "token2", false),
                CreateSession(user.UserId, "token3", true) // Revoked
            };
            _context.Sessions.AddRange(sessions);
            await _context.SaveChangesAsync();

            var result = await _sessionService.GetActiveSessionCountAsync(user.UserId);

            Assert.That(result, Is.EqualTo(2));
        }

        [Test]
        public async Task IsLocationSuspiciousAsync_WithBlockedCountry_ShouldReturnTrue()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = await _sessionService.IsLocationSuspiciousAsync(user.UserId, "CN", "Beijing", "192.168.1.1");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task CheckLoginVelocityAsync_WithExcessiveAttempts_ShouldReturnFalse()
        {
            for (int i = 0; i < 6; i++)
            {
                // FIXED: Include required FailureReason property
                var loginAttempt = new LoginAttempt
                {
                    Email = "test@example.com",
                    IpAddress = "192.168.1.1",
                    AttemptTime = DateTime.UtcNow.AddMinutes(-30),
                    IsSuccessful = false,
                    FailureReason = "Invalid password", // Required property now set
                    UserAgent = "Test",
                    Country = "Local",
                    City = "Local"
                };
                _context.LoginAttempts.Add(loginAttempt);
            }
            await _context.SaveChangesAsync();

            var result = await _sessionService.CheckLoginVelocityAsync("test@example.com", "192.168.1.1");

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task LogLoginAttemptAsync_ShouldLogAttempt()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // FIXED: Pass failureReason parameter to method to ensure FailureReason is set
            await _sessionService.LogLoginAttemptAsync(user.UserId, "test@example.com", "192.168.1.1", "TestAgent", true, "Success");

            var loginAttempt = await _context.LoginAttempts.FirstOrDefaultAsync(la => la.Email == "test@example.com");
            Assert.That(loginAttempt, Is.Not.Null);
            Assert.That(loginAttempt.IsSuccessful, Is.True);
        }

        [Test]
        public async Task CreateSecurityAlertAsync_ShouldCreateAlert()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _sessionService.CreateSecurityAlertAsync(user.UserId, "TEST_ALERT", "Test alert", "192.168.1.1", "Local");

            var alert = await _context.SecurityAlerts.FirstOrDefaultAsync(sa => sa.UserId == user.UserId);
            Assert.That(alert, Is.Not.Null);
            Assert.That(alert.AlertType, Is.EqualTo("TEST_ALERT"));
        }

        [Test]
        public async Task IsSessionActiveAsync_WithValidToken_ShouldReturnTrue()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var session = CreateSession(user.UserId, "active-token", false);
            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            var result = await _sessionService.IsSessionActiveAsync("active-token");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task ForceLogoutUserAsync_ShouldRevokeAllSessions()
        {
            var user = CreateUser("test@example.com");
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var sessions = new[]
            {
                CreateSession(user.UserId, "token1", false),
                CreateSession(user.UserId, "token2", false)
            };
            _context.Sessions.AddRange(sessions);
            await _context.SaveChangesAsync();

            var result = await _sessionService.ForceLogoutUserAsync(user.UserId, "Admin action");

            Assert.That(result, Is.True);
            var activeSessions = await _sessionService.GetActiveSessionsAsync(user.UserId);
            Assert.That(activeSessions.Count, Is.EqualTo(0));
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

        private Session CreateSession(int userId, string token, bool isRevoked) => new Session
        {
            UserId = userId,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(1),
            CreatedAt = DateTime.UtcNow,
            LastActivity = DateTime.UtcNow,
            IsRevoked = isRevoked,
            DeviceFingerprint = "web",
            IpAddress = "192.168.1.1",
            UserAgent = "Test",
            Country = "Local",
            City = "Local"
        };
    }
}
