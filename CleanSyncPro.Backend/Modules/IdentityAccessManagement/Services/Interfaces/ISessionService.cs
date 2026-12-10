using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces
{
    public interface ISessionService
    {
        // Core session management
        Task<List<Session>> GetActiveSessionsAsync(int userId);
        Task<Session> CreateSessionAsync(Session session);
        Task<bool> RevokeSessionAsync(int userId, int sessionId);
        Task<bool> RevokeAllOtherSessionsAsync(int userId, string currentToken);

        // Concurrent session control with device limits
        Task<bool> CheckConcurrentSessionLimitAsync(int userId, string deviceFingerprint);
        Task RevokeOldestSessionAsync(int userId);
        Task<int> GetActiveSessionCountAsync(int userId);

        // Geolocation-based access restrictions
        Task<bool> IsLocationSuspiciousAsync(int userId, string country, string city, string ipAddress);
        Task<(string country, string city)> GetLocationFromIPAsync(string ipAddress);
        Task<List<string>> GetUserLoginCountriesAsync(int userId, int days = 30);

        // Suspicious activity detection (velocity checks)
        Task<bool> CheckLoginVelocityAsync(string email, string ipAddress);
        Task LogLoginAttemptAsync(int? userId, string email, string ipAddress, string userAgent, bool isSuccessful, string failureReason = null);
        Task<List<LoginAttempt>> GetRecentFailedAttemptsAsync(string email, int hours = 24);
        Task<bool> IsIPAddressBlockedAsync(string ipAddress);

        // Security alerting
        Task CreateSecurityAlertAsync(int userId, string alertType, string description, string ipAddress, string location);
        Task<List<SecurityAlert>> GetUnresolvedAlertsAsync(int userId);
        Task<bool> ResolveSecurityAlertAsync(int alertId);

        // Session information and management
        Task<List<SessionInfo>> GetSessionInfoAsync(int userId);
        Task UpdateSessionActivityAsync(string token);
        Task<bool> IsSessionActiveAsync(string token);
        Task CleanupExpiredSessionsAsync();

        // Advanced session features
        Task<bool> ForceLogoutUserAsync(int userId, string reason);
        Task<Dictionary<string, object>> GetSessionAnalyticsAsync(int userId);
    }

    public class SessionInfo
    {
        public int SessionId { get; set; }
        public string DeviceFingerprint { get; set; }
        public string IpAddress { get; set; }
        public string Location { get; set; }
        public string UserAgent { get; set; }
        public System.DateTime CreatedAt { get; set; }
        public System.DateTime LastActivity { get; set; }
        public bool IsCurrent { get; set; }
        public bool IsActive { get; set; }
    }
}
