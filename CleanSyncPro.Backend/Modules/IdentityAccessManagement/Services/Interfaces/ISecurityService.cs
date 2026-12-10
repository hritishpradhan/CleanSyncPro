using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces
{
    public interface ISecurityService
    {
        // Password history and security
        Task<bool> IsPasswordReusedAsync(int userId, string newPassword);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<List<PasswordHistory>> GetPasswordHistoryAsync(int userId, int count = 5);
        Task SavePasswordHistoryAsync(int userId, string passwordHash);

        // Breached password detection
        Task<bool> IsPasswordBreachedAsync(string password);
        Task<bool> CheckPasswordAgainstBreachDatabaseAsync(string passwordHash);
        Task MarkPasswordAsBreachedAsync(int userId, string passwordHash);

        // Security challenge questions
        Task<bool> SetSecurityQuestionAsync(int userId, string question, string answer);
        Task<bool> VerifySecurityAnswerAsync(int userId, string answer);
        Task<string> GetSecurityQuestionAsync(int userId);

        // Account security and lockdown
        Task<bool> IsAccountLockedAsync(int userId);
        Task<bool> LockAccountAsync(int userId, string reason, int durationMinutes = 30);
        Task<bool> UnlockAccountAsync(int userId, string reason);
        Task HandleFailedLoginAttemptAsync(int userId);
        Task ResetFailedLoginAttemptsAsync(int userId);

        // Automated security lockdown procedures
        Task<bool> InitiateSecurityLockdownAsync(int userId, string triggerReason);
        Task<bool> IsUserUnderSecurityReviewAsync(int userId);
        Task<List<SecurityAlert>> GetCriticalSecurityAlertsAsync();
        Task<bool> AutoResolveSecurityIncidentAsync(int alertId);

        // Distributed locking for security operations
        Task<bool> AcquireDistributedLockAsync(string lockName, string resourceId, int durationMinutes = 5);
        Task<bool> ReleaseDistributedLockAsync(string lockName, string resourceId);
        Task<bool> IsResourceLockedAsync(string lockName, string resourceId);
        Task CleanupExpiredLocksAsync();

        // Secret rotation
        Task<string> RotateJwtSecretAsync();
        Task<bool> UpdateTotpSecretAsync(int userId);
        Task<bool> RotateBackupCodesAsync(int userId);
    }
}
