using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Security;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services
{
    public class SecurityService : ISecurityService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLogService;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        // Security configuration constants
        private const int MAX_PASSWORD_HISTORY = 5;
        private const int MAX_FAILED_ATTEMPTS = 5;
        private const int DEFAULT_LOCKOUT_MINUTES = 30;
        private const int SECURITY_REVIEW_THRESHOLD = 3; // Critical alerts before review

        public SecurityService(AppDbContext context, IAuditLogService auditLogService,
            IConfiguration configuration, HttpClient httpClient)
        {
            _context = context;
            _auditLogService = auditLogService;
            _configuration = configuration;
            _httpClient = httpClient;
        }

        // Password history and security
        public async Task<bool> IsPasswordReusedAsync(int userId, string newPassword)
        {
            var recentPasswords = await GetPasswordHistoryAsync(userId, MAX_PASSWORD_HISTORY);

            foreach (var passwordHistory in recentPasswords)
            {
                if (PasswordHasher.VerifyPassword(newPassword, passwordHistory.PasswordHash))
                {
                    return true; // Password has been used before
                }
            }

            return false;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) throw new Exception("User not found");

            // Verify current password
            if (!PasswordHasher.VerifyPassword(currentPassword, user.PasswordHash))
                throw new Exception("Current password is incorrect");

            // Check password reuse
            if (await IsPasswordReusedAsync(userId, newPassword))
                throw new Exception($"Cannot reuse any of your last {MAX_PASSWORD_HISTORY} passwords");

            // Check if password is breached
            if (await IsPasswordBreachedAsync(newPassword))
                throw new Exception("This password has been found in data breaches. Please choose a different password.");

            // Save current password to history before changing
            await SavePasswordHistoryAsync(userId, user.PasswordHash);

            // Update password
            user.PasswordHash = PasswordHasher.HashPassword(newPassword);
            user.LastPasswordChangeAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _auditLogService.LogActionAsync(userId, "PASSWORD_CHANGED_SECURE");

            return true;
        }

        public async Task<List<PasswordHistory>> GetPasswordHistoryAsync(int userId, int count = 5)
        {
            return await _context.PasswordHistories
                .Where(ph => ph.UserId == userId)
                .OrderByDescending(ph => ph.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task SavePasswordHistoryAsync(int userId, string passwordHash)
        {
            var passwordHistory = new PasswordHistory
            {
                UserId = userId,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow
            };

            _context.PasswordHistories.Add(passwordHistory);

            // Keep only the last MAX_PASSWORD_HISTORY entries
            var oldPasswords = await _context.PasswordHistories
                .Where(ph => ph.UserId == userId)
                .OrderByDescending(ph => ph.CreatedAt)
                .Skip(MAX_PASSWORD_HISTORY)
                .ToListAsync();

            if (oldPasswords.Any())
            {
                _context.PasswordHistories.RemoveRange(oldPasswords);
            }

            await _context.SaveChangesAsync();
        }

        // Breached password detection (simplified implementation)
        public async Task<bool> IsPasswordBreachedAsync(string password)
        {
            try
            {
                // Simple common password check (in production, use HaveIBeenPwned API)
                var commonPasswords = new[]
                {
                    "password", "123456", "123456789", "12345678", "12345",
                    "qwerty", "abc123", "password123", "admin", "letmein"
                };

                if (commonPasswords.Contains(password.ToLower()))
                    return true;

                // For training purposes, simulate breach check
                var hash = ComputeSha1Hash(password);
                return await CheckPasswordAgainstBreachDatabaseAsync(hash);
            }
            catch (Exception)
            {
                // If breach check fails, don't block the password change
                return false;
            }
        }

        public async Task<bool> CheckPasswordAgainstBreachDatabaseAsync(string passwordHash)
        {
            // Simplified implementation for training
            // In production, integrate with HaveIBeenPwned API
            await Task.Delay(100); // Simulate API call

            // For demonstration, mark some specific hashes as "breached"
            var knownBreachedHashes = new[]
            {
                "5E884898DA28047151D0E56F8DC6292773603D0D6AABBDD62A11EF721D1542D8", // "password"
                "7C4A8D09CA3762AF61E59520943DC26494F8941B", // "123456"
            };

            return knownBreachedHashes.Contains(passwordHash.ToUpper());
        }

        public async Task MarkPasswordAsBreachedAsync(int userId, string passwordHash)
        {
            var passwordHistory = await _context.PasswordHistories
                .FirstOrDefaultAsync(ph => ph.UserId == userId && ph.PasswordHash == passwordHash);

            if (passwordHistory != null)
            {
                passwordHistory.IsBreached = true;
                passwordHistory.BreachDetectedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                await _auditLogService.LogActionAsync(userId, "PASSWORD_MARKED_BREACHED");
            }
        }

        // Security challenge questions
        public async Task<bool> SetSecurityQuestionAsync(int userId, string question, string answer)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.SecurityQuestion = question;
            user.SecurityAnswerHash = PasswordHasher.HashPassword(answer.ToLower().Trim());

            await _context.SaveChangesAsync();
            await _auditLogService.LogActionAsync(userId, "SECURITY_QUESTION_SET");

            return true;
        }

        public async Task<bool> VerifySecurityAnswerAsync(int userId, string answer)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.SecurityAnswerHash))
                return false;

            var isValid = PasswordHasher.VerifyPassword(answer.ToLower().Trim(), user.SecurityAnswerHash);

            if (isValid)
            {
                await _auditLogService.LogActionAsync(userId, "SECURITY_ANSWER_VERIFIED");
            }
            else
            {
                await _auditLogService.LogActionAsync(userId, "SECURITY_ANSWER_FAILED");
            }

            return isValid;
        }

        public async Task<string> GetSecurityQuestionAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user?.SecurityQuestion ?? string.Empty;
        }

        // Account security and lockdown
        public async Task<bool> IsAccountLockedAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            return user?.IsAccountLocked ?? false;
        }

        public async Task<bool> LockAccountAsync(int userId, string reason, int durationMinutes = 30)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.LockedUntil = DateTime.UtcNow.AddMinutes(durationMinutes);
            user.FailedLoginAttempts = 0; // Reset counter

            await _context.SaveChangesAsync();
            await _auditLogService.LogActionAsync(userId, "ACCOUNT_LOCKED", $"Reason: {reason}, Duration: {durationMinutes}min");

            return true;
        }

        public async Task<bool> UnlockAccountAsync(int userId, string reason)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return false;

            user.LockedUntil = null;
            user.FailedLoginAttempts = 0;

            await _context.SaveChangesAsync();
            await _auditLogService.LogActionAsync(userId, "ACCOUNT_UNLOCKED", $"Reason: {reason}");

            return true;
        }

        public async Task HandleFailedLoginAttemptAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return;

            user.FailedLoginAttempts++;

            if (user.FailedLoginAttempts >= MAX_FAILED_ATTEMPTS)
            {
                await LockAccountAsync(userId, "Maximum failed login attempts exceeded", DEFAULT_LOCKOUT_MINUTES);
            }
            else
            {
                await _context.SaveChangesAsync();
            }

            await _auditLogService.LogActionAsync(userId, "FAILED_LOGIN_ATTEMPT",
                $"Attempt {user.FailedLoginAttempts}/{MAX_FAILED_ATTEMPTS}");
        }

        public async Task ResetFailedLoginAttemptsAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return;

            user.FailedLoginAttempts = 0;
            await _context.SaveChangesAsync();
        }

        // Automated security lockdown procedures
        public async Task<bool> InitiateSecurityLockdownAsync(int userId, string triggerReason)
        {
            // Lock the account
            await LockAccountAsync(userId, $"Security lockdown triggered: {triggerReason}", 60); // 1 hour

            // Revoke all active sessions
            var activeSessions = await _context.Sessions
                .Where(s => s.UserId == userId && !s.IsRevoked && s.ExpiresAt > DateTime.UtcNow)
                .ToListAsync();

            foreach (var session in activeSessions)
            {
                session.IsRevoked = true;
            }

            // Create critical security alert
            var alert = new SecurityAlert
            {
                UserId = userId,
                AlertType = "SECURITY_LOCKDOWN",
                Description = $"Automated security lockdown initiated: {triggerReason}",
                IpAddress = "",
                Location = "",
                IsResolved = false,
                AlertTime = DateTime.UtcNow
            };

            _context.SecurityAlerts.Add(alert);
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(userId, "SECURITY_LOCKDOWN_INITIATED", triggerReason);
            return true;
        }

        public async Task<bool> IsUserUnderSecurityReviewAsync(int userId)
        {
            var criticalAlerts = await _context.SecurityAlerts
                .Where(sa => sa.UserId == userId && !sa.IsResolved)
                .Where(sa => sa.AlertType.Contains("CRITICAL") || sa.AlertType.Contains("LOCKDOWN"))
                .CountAsync();

            return criticalAlerts >= SECURITY_REVIEW_THRESHOLD;
        }

        public async Task<List<SecurityAlert>> GetCriticalSecurityAlertsAsync()
        {
            return await _context.SecurityAlerts
                .Where(sa => !sa.IsResolved)
                .Where(sa => sa.AlertType.Contains("CRITICAL") ||
                           sa.AlertType.Contains("LOCKDOWN") ||
                           sa.AlertType.Contains("BLOCKED_COUNTRY"))
                .OrderByDescending(sa => sa.AlertTime)
                .Take(50)
                .ToListAsync();
        }

        public async Task<bool> AutoResolveSecurityIncidentAsync(int alertId)
        {
            var alert = await _context.SecurityAlerts.FindAsync(alertId);
            if (alert == null) return false;

            // Auto-resolve based on alert type
            if (alert.AlertType == "NEW_LOCATION" &&
                alert.AlertTime < DateTime.UtcNow.AddDays(-7)) // Auto-resolve after 7 days
            {
                alert.IsResolved = true;
                await _context.SaveChangesAsync();
                await _auditLogService.LogActionAsync(alert.UserId, "SECURITY_ALERT_AUTO_RESOLVED", $"AlertId: {alertId}");
                return true;
            }

            return false;
        }

        // Distributed locking for security operations
        public async Task<bool> AcquireDistributedLockAsync(string lockName, string resourceId, int durationMinutes = 5)
        {
            var lockKey = $"{lockName}_{resourceId}";
            var ownerId = Environment.MachineName + "_" + Guid.NewGuid().ToString("N")[..8];

            // Check if lock already exists and is not expired
            var existingLock = await _context.DistributedLocks
                .FirstOrDefaultAsync(dl => dl.LockName == lockKey && !dl.IsExpired);

            if (existingLock != null)
                return false; // Lock is already held

            var distributedLock = new DistributedLock
            {
                LockName = lockKey,
                ResourceId = resourceId,
                OwnerId = ownerId,
                AcquiredAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(durationMinutes),
                Operation = $"Security operation on {resourceId}"
            };

            _context.DistributedLocks.Add(distributedLock);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ReleaseDistributedLockAsync(string lockName, string resourceId)
        {
            var lockKey = $"{lockName}_{resourceId}";
            var existingLock = await _context.DistributedLocks
                .FirstOrDefaultAsync(dl => dl.LockName == lockKey && !dl.IsExpired);

            if (existingLock == null) return false;

            _context.DistributedLocks.Remove(existingLock);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsResourceLockedAsync(string lockName, string resourceId)
        {
            var lockKey = $"{lockName}_{resourceId}";
            return await _context.DistributedLocks.AnyAsync(dl => dl.LockName == lockKey && !dl.IsExpired);
        }

        public async Task CleanupExpiredLocksAsync()
        {
            var currentTime = DateTime.UtcNow;
            var expiredLocks = await _context.DistributedLocks
                .Where(dl => dl.ExpiresAt < currentTime)
                .ToListAsync();

            if (expiredLocks.Any())
            {
                _context.DistributedLocks.RemoveRange(expiredLocks);
                await _context.SaveChangesAsync();
                await _auditLogService.LogActionAsync(0, "EXPIRED_LOCKS_CLEANED", $"Count: {expiredLocks.Count}");
            }
        }


        // Secret rotation
        public async Task<string> RotateJwtSecretAsync()
        {
            // Generate new JWT secret
            var newSecret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            // In production, update configuration and restart services
            // For training purposes, just log the rotation
            await _auditLogService.LogActionAsync(0, "JWT_SECRET_ROTATED");

            return newSecret;
        }

        public async Task<bool> UpdateTotpSecretAsync(int userId)
        {
            var totpSettings = await _context.TotpSettings.FirstOrDefaultAsync(ts => ts.UserId == userId);
            if (totpSettings == null) return false;

            totpSettings.SecretKey = TotpAuthenticator.GenerateSecretKey();
            totpSettings.IsEnabled = false; // Require re-enablement
            totpSettings.CreatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            await _auditLogService.LogActionAsync(userId, "TOTP_SECRET_ROTATED");

            return true;
        }

        public async Task<bool> RotateBackupCodesAsync(int userId)
        {
            // Remove existing backup codes
            var existingCodes = await _context.BackupCodes.Where(bc => bc.UserId == userId).ToListAsync();
            _context.BackupCodes.RemoveRange(existingCodes);

            // Generate new backup codes
            for (int i = 0; i < 8; i++)
            {
                var code = GenerateBackupCode();
                var backupCode = new BackupCode
                {
                    UserId = userId,
                    Code = PasswordHasher.HashPassword(code)
                };
                _context.BackupCodes.Add(backupCode);
            }

            await _context.SaveChangesAsync();
            await _auditLogService.LogActionAsync(userId, "BACKUP_CODES_ROTATED");

            return true;
        }

        // Helper methods
        private string ComputeSha1Hash(string input)
        {
            using var sha1 = SHA1.Create();
            var hash = sha1.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(hash);
        }

        private string GenerateBackupCode()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[6];
            rng.GetBytes(bytes);
            var base64 = Convert.ToBase64String(bytes).Replace("+", "").Replace("/", "").Replace("=", "");

            while (base64.Length < 8)
            {
                rng.GetBytes(bytes);
                base64 = Convert.ToBase64String(bytes).Replace("+", "").Replace("/", "").Replace("=", "");
            }

            return base64[..8].ToUpper();
        }
    }
}
