using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Security;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Tests.Modules.IdentityAccessManagement.Services
{
    [TestFixture]
    public class AuthServiceTests
    {
        private AppDbContext _context;
        private AuthService _authService;
        private Mock<IAuditLogService> _mockAuditLogService;
        private JwtTokenGenerator _jwtTokenGenerator;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new AppDbContext(options);

            _mockAuditLogService = new Mock<IAuditLogService>();

            // Create proper configuration for JWT
            var configuration = CreateTestConfiguration();
            _jwtTokenGenerator = new JwtTokenGenerator(configuration);

            _authService = new AuthService(_context, _jwtTokenGenerator, _mockAuditLogService.Object);
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

        [Test]
        public async Task RegisterAsync_ShouldWork()
        {
            var request = new RegisterRequest
            {
                FullName = "Test User",
                Email = "test@test.com",
                Phone = "1234567890",
                Password = "Pass123!",
                Role = "consumer"
            };

            var result = await _authService.RegisterAsync(request);

            Assert.That(result.Email, Is.EqualTo("test@test.com"));
            Assert.That(result.Token, Is.Not.Null);
        }

        [Test]
        public async Task LoginAsync_ShouldWork()
        {
            var user = CreateUser("login@test.com", "Pass123!");
            var role = CreateRole("consumer");
            await SaveUserWithRole(user, role);

            var request = new LoginRequest
            {
                Email = "login@test.com",
                Password = "Pass123!",
                Role = "consumer"
            };

            var result = await _authService.LoginAsync(request);

            Assert.That(result.Token, Is.Not.Null);
            Assert.That(result.Email, Is.EqualTo("login@test.com"));
        }

        [Test]
        public async Task IsTokenValidAsync_ShouldWork()
        {
            var user = CreateUser("token@test.com");
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            await _context.Sessions.AddAsync(CreateSession(user.UserId, "valid-token"));
            await _context.SaveChangesAsync();

            var result = await _authService.IsTokenValidAsync("valid-token");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task RevokeTokenAsync_ShouldWork()
        {
            var user = CreateUser("revoke@test.com");
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            await _context.Sessions.AddAsync(CreateSession(user.UserId, "revoke-token"));
            await _context.SaveChangesAsync();

            await _authService.RevokeTokenAsync("revoke-token");

            var session = await _context.Sessions.FirstAsync(s => s.Token == "revoke-token");
            Assert.That(session.IsRevoked, Is.True);
        }

        [Test]
        public async Task SendOtpAsync_ShouldWork()
        {
            var user = CreateUser("otp@test.com");
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var request = new OtpRequest
            {
                Email = "otp@test.com",
                OtpType = "SMS"
            };

            var otp = await _authService.SendOtpAsync(request);

            Assert.That(otp.Length, Is.EqualTo(6));
        }

        [Test]
        public async Task RegisterDeviceAsync_ShouldWork()
        {
            var user = CreateUser("device@test.com");
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var result = await _authService.RegisterDeviceAsync(user.UserId, "device123");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task IsDeviceTrustedAsync_ShouldWork()
        {
            var user = CreateUser("trusted@test.com");
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            await _context.DeviceFingerprints.AddAsync(new DeviceFingerprint
            {
                UserId = user.UserId,
                Fingerprint = "trusted123"
            });
            await _context.SaveChangesAsync();

            var result = await _authService.IsDeviceTrustedAsync(user.UserId, "trusted123");

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task GenerateBackupCodesAsync_ShouldWork()
        {
            var user = CreateUser("backup@test.com");
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var codes = await _authService.GenerateBackupCodesAsync(user.UserId);

            Assert.That(codes.Count, Is.EqualTo(8));
        }

        [Test]
        public async Task VerifyBackupCodeAsync_ShouldWork()
        {
            var user = CreateUser("verify@test.com");
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var plainCode = "TEST1234";
            await _context.BackupCodes.AddAsync(new BackupCode
            {
                UserId = user.UserId,
                Code = PasswordHasher.HashPassword(plainCode)
            });
            await _context.SaveChangesAsync();

            var result = await _authService.VerifyBackupCodeAsync(user.UserId, plainCode);

            Assert.That(result, Is.True);
        }

        // Helper method to create proper test configuration
        private static IConfiguration CreateTestConfiguration()
        {
            var inMemorySettings = new Dictionary<string, string>
            {
                {"Jwt:SecretKey", "MyTestSecretKeyForJwtTokenGeneration123456789012345"}, // Must be at least 32 chars
                {"Jwt:Issuer", "TestIssuer"},
                {"Jwt:Audience", "TestAudience"},
                {"Jwt:Key", "MyTestSecretKeyForJwtTokenGeneration123456789012345"} // Alternative key name
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings)
                .Build();
        }

        private User CreateUser(string email, string password = "defaultpass")
        {
            return new User
            {
                Email = email,
                FullName = "Test User",
                Phone = "1234567890",
                PasswordHash = PasswordHasher.HashPassword(password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                HireDate = DateTime.UtcNow,
                PerformanceScore = 0,
                FailedLoginAttempts = 0,
                LastPasswordChangeAt = DateTime.UtcNow,
                LastPerformanceUpdate = DateTime.UtcNow
            };
        }

        private Role CreateRole(string name) => new Role
        {
            RoleName = name,
            Level = 4,
            Description = $"{name} Role",
            CanImpersonate = false,
            IsAutoAssignable = true
        };

        private Session CreateSession(int userId, string token) => new Session
        {
            UserId = userId,
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddDays(1),
            CreatedAt = DateTime.UtcNow,
            LastActivity = DateTime.UtcNow,
            IsRevoked = false,
            DeviceFingerprint = "web",
            IpAddress = "127.0.0.1",
            UserAgent = "Test",
            Country = "Local",
            City = "Local"
        };

        private async Task SaveUserWithRole(User user, Role role)
        {
            _context.Users.Add(user);
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            _context.UserRoles.Add(new UserRole { UserId = user.UserId, RoleId = role.RoleId });
            await _context.SaveChangesAsync();
        }
    }
}
