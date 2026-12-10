using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services
{
    public class SessionService : ISessionService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLogService;
        private readonly HttpClient _httpClient;

        // Configuration constants for session security
        private const int MAX_CONCURRENT_SESSIONS = 3;
        private const int MAX_LOGIN_ATTEMPTS_PER_HOUR = 5;
        private const int MAX_LOGIN_ATTEMPTS_PER_IP_PER_HOUR = 10;
        private readonly string[] BLOCKED_COUNTRIES = { "CN", "RU", "KP", "IR" };
        private readonly string[] SUSPICIOUS_COUNTRIES = { "TOR", "VPN" };

        public SessionService(AppDbContext context, IAuditLogService auditLogService, HttpClient httpClient)
        {
            _context = context;
            _auditLogService = auditLogService;
            _httpClient = httpClient;
        }

        // Core session management
        public async Task<List<Session>> GetActiveSessionsAsync(int userId)
        {
            return await _context.Sessions
                .Where(s => s.UserId == userId && !s.IsRevoked && s.ExpiresAt > DateTime.UtcNow)
                .OrderByDescending(s => s.LastActivity)
                .ToListAsync();
        }

        public async Task<Session> CreateSessionAsync(Session session)
        {
            // Check concurrent session limits before creating
            await CheckConcurrentSessionLimitAsync(session.UserId, session.DeviceFingerprint ?? "unknown");

            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(session.UserId, "SESSION_CREATED",
                $"IP: {session.IpAddress}, Location: {session.City}, {session.Country}");

            return session;
        }

        public async Task<bool> RevokeSessionAsync(int userId, int sessionId)
        {
            var session = await _context.Sessions
                .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.UserId == userId && !s.IsRevoked);

            if (session == null) return false;

            session.IsRevoked = true;
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(userId, "SESSION_REVOKED", $"SessionId: {sessionId}");
            return true;
        }

        public async Task<bool> RevokeAllOtherSessionsAsync(int userId, string currentToken)
        {
            var sessions = await _context.Sessions
                .Where(s => s.UserId == userId && s.Token != currentToken && !s.IsRevoked)
                .ToListAsync();

            if (!sessions.Any()) return false;

            foreach (var session in sessions)
            {
                session.IsRevoked = true;
            }

            await _context.SaveChangesAsync();
            await _auditLogService.LogActionAsync(userId, "ALL_OTHER_SESSIONS_REVOKED", $"Count: {sessions.Count}");
            return true;
        }

        // Concurrent session control with device limits
        public async Task<bool> CheckConcurrentSessionLimitAsync(int userId, string deviceFingerprint)
        {
            var activeSessions = await GetActiveSessionsAsync(userId);

            // Allow multiple sessions from same device
            var deviceSessions = activeSessions.Where(s => s.DeviceFingerprint == deviceFingerprint).ToList();
            if (deviceSessions.Any()) return true;

            // Check total session limit
            if (activeSessions.Count >= MAX_CONCURRENT_SESSIONS)
            {
                await CreateSecurityAlertAsync(userId, "CONCURRENT_SESSIONS",
                    $"User exceeded maximum concurrent sessions ({MAX_CONCURRENT_SESSIONS})", "", "");

                // Automatically revoke oldest session
                await RevokeOldestSessionAsync(userId);
            }

            return true;
        }

        public async Task RevokeOldestSessionAsync(int userId)
        {
            var oldestSession = await _context.Sessions
                .Where(s => s.UserId == userId && !s.IsRevoked && s.ExpiresAt > DateTime.UtcNow)
                .OrderBy(s => s.LastActivity)
                .FirstOrDefaultAsync();

            if (oldestSession != null)
            {
                oldestSession.IsRevoked = true;
                await _context.SaveChangesAsync();
                await _auditLogService.LogActionAsync(userId, "SESSION_REVOKED_CONCURRENT_LIMIT");
            }
        }

        public async Task<int> GetActiveSessionCountAsync(int userId)
        {
            return await _context.Sessions
                .CountAsync(s => s.UserId == userId && !s.IsRevoked && s.ExpiresAt > DateTime.UtcNow);
        }

        // Geolocation-based access restrictions
        public async Task<bool> IsLocationSuspiciousAsync(int userId, string country, string city, string ipAddress)
        {
            if (string.IsNullOrEmpty(country)) return false;

            // Check blocked countries
            if (BLOCKED_COUNTRIES.Contains(country.ToUpper()))
            {
                await CreateSecurityAlertAsync(userId, "BLOCKED_COUNTRY",
                    $"Login attempt from blocked country: {country}", ipAddress, $"{city}, {country}");
                return true; // Block login
            }

            // Check suspicious countries (alert but don't block)
            if (SUSPICIOUS_COUNTRIES.Contains(country.ToUpper()))
            {
                await CreateSecurityAlertAsync(userId, "SUSPICIOUS_COUNTRY",
                    $"Login from suspicious country/service: {country}", ipAddress, $"{city}, {country}");
            }

            // Check user's historical login locations
            var recentLocations = await GetUserLoginCountriesAsync(userId, 30);

            if (recentLocations.Any() && !recentLocations.Contains(country))
            {
                await CreateSecurityAlertAsync(userId, "NEW_LOCATION",
                    $"First-time login from: {country}", ipAddress, $"{city}, {country}");
            }

            return false; // Allow login but with alerts
        }

        public async Task<(string country, string city)> GetLocationFromIPAsync(string ipAddress)
        {
            try
            {
                if (ipAddress == "::1" || ipAddress == "127.0.0.1")
                    return ("Local", "Local");

                var response = await _httpClient.GetStringAsync($"http://ip-api.com/json/{ipAddress}");
                var locationData = JsonSerializer.Deserialize<IpApiResponse>(response);

                if (locationData?.status == "success")
                {
                    return (locationData.country ?? "Unknown", locationData.city ?? "Unknown");
                }
            }
            catch (Exception)
            {
                // Log error but don't fail authentication
            }

            return ("Unknown", "Unknown");
        }

        public async Task<List<string>> GetUserLoginCountriesAsync(int userId, int days = 30)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-days);

            return await _context.LoginAttempts
                .Where(la => la.UserId == userId && la.IsSuccessful && la.AttemptTime > cutoffDate)
                .Select(la => la.Country)
                .Distinct()
                .Where(c => !string.IsNullOrEmpty(c))
                .ToListAsync();
        }

        // Suspicious activity detection (velocity checks)
        public async Task<bool> CheckLoginVelocityAsync(string email, string ipAddress)
        {
            var oneHourAgo = DateTime.UtcNow.AddHours(-1);

            // Check failed attempts for this email
            var emailFailedAttempts = await _context.LoginAttempts
                .CountAsync(la => la.Email == email &&
                                la.AttemptTime > oneHourAgo &&
                                !la.IsSuccessful);

            if (emailFailedAttempts >= MAX_LOGIN_ATTEMPTS_PER_HOUR)
            {
                await _auditLogService.LogActionAsync(0, "VELOCITY_LIMIT_EXCEEDED_EMAIL", email);
                return false;
            }

            // Check failed attempts from this IP
            var ipFailedAttempts = await _context.LoginAttempts
                .CountAsync(la => la.IpAddress == ipAddress &&
                                la.AttemptTime > oneHourAgo &&
                                !la.IsSuccessful);

            if (ipFailedAttempts >= MAX_LOGIN_ATTEMPTS_PER_IP_PER_HOUR)
            {
                await _auditLogService.LogActionAsync(0, "VELOCITY_LIMIT_EXCEEDED_IP", ipAddress);
                return false;
            }

            return true;
        }

        public async Task LogLoginAttemptAsync(int? userId, string email, string ipAddress, string userAgent, bool isSuccessful, string failureReason = null)
        {
            var (country, city) = await GetLocationFromIPAsync(ipAddress);

            var loginAttempt = new LoginAttempt
            {
                UserId = userId,
                Email = email,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                Country = country,
                City = city,
                IsSuccessful = isSuccessful,
                FailureReason = failureReason,
                AttemptTime = DateTime.UtcNow
            };

            _context.LoginAttempts.Add(loginAttempt);
            await _context.SaveChangesAsync();

            // Create security alerts for suspicious patterns
            if (!isSuccessful && userId.HasValue)
            {
                var recentFailedAttempts = await GetRecentFailedAttemptsAsync(email, 1);
                if (recentFailedAttempts.Count >= 3)
                {
                    await CreateSecurityAlertAsync(userId.Value, "MULTIPLE_FAILED_LOGINS",
                        $"Multiple failed login attempts detected", ipAddress, $"{city}, {country}");
                }
            }
        }

        public async Task<List<LoginAttempt>> GetRecentFailedAttemptsAsync(string email, int hours = 24)
        {
            var cutoffTime = DateTime.UtcNow.AddHours(-hours);

            return await _context.LoginAttempts
                .Where(la => la.Email == email && !la.IsSuccessful && la.AttemptTime > cutoffTime)
                .OrderByDescending(la => la.AttemptTime)
                .ToListAsync();
        }

        public async Task<bool> IsIPAddressBlockedAsync(string ipAddress)
        {
            var oneHourAgo = DateTime.UtcNow.AddHours(-1);
            var failedAttempts = await _context.LoginAttempts
                .CountAsync(la => la.IpAddress == ipAddress &&
                                !la.IsSuccessful &&
                                la.AttemptTime > oneHourAgo);

            return failedAttempts >= MAX_LOGIN_ATTEMPTS_PER_IP_PER_HOUR;
        }

        // Security alerting
        public async Task CreateSecurityAlertAsync(int userId, string alertType, string description, string ipAddress, string location)
        {
            var alert = new SecurityAlert
            {
                UserId = userId,
                AlertType = alertType,
                Description = description,
                IpAddress = ipAddress,
                Location = location,
                IsResolved = false,
                AlertTime = DateTime.UtcNow
            };

            _context.SecurityAlerts.Add(alert);
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(userId, "SECURITY_ALERT_CREATED", $"{alertType}: {description}");
        }

        public async Task<List<SecurityAlert>> GetUnresolvedAlertsAsync(int userId)
        {
            return await _context.SecurityAlerts
                .Where(sa => sa.UserId == userId && !sa.IsResolved)
                .OrderByDescending(sa => sa.AlertTime)
                .ToListAsync();
        }

        public async Task<bool> ResolveSecurityAlertAsync(int alertId)
        {
            var alert = await _context.SecurityAlerts.FindAsync(alertId);
            if (alert == null) return false;

            alert.IsResolved = true;
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(alert.UserId, "SECURITY_ALERT_RESOLVED", $"AlertId: {alertId}");
            return true;
        }

        // Session information and management
        public async Task<List<SessionInfo>> GetSessionInfoAsync(int userId)
        {
            var sessions = await GetActiveSessionsAsync(userId);

            return sessions.Select(s => new SessionInfo
            {
                SessionId = s.SessionId,
                DeviceFingerprint = s.DeviceFingerprint,
                IpAddress = s.IpAddress,
                Location = $"{s.City}, {s.Country}",
                UserAgent = s.UserAgent,
                CreatedAt = s.CreatedAt,
                LastActivity = s.LastActivity,
                IsCurrent = false, // Would need current token to determine
                IsActive = !s.IsRevoked && s.ExpiresAt > DateTime.UtcNow
            }).ToList();
        }

        public async Task UpdateSessionActivityAsync(string token)
        {
            var session = await _context.Sessions
                .FirstOrDefaultAsync(s => s.Token == token && !s.IsRevoked);

            if (session != null)
            {
                session.LastActivity = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> IsSessionActiveAsync(string token)
        {
            return await _context.Sessions.AnyAsync(s =>
                s.Token == token &&
                !s.IsRevoked &&
                s.ExpiresAt > DateTime.UtcNow);
        }

        public async Task CleanupExpiredSessionsAsync()
        {
            var expiredSessions = await _context.Sessions
                .Where(s => s.ExpiresAt < DateTime.UtcNow || s.IsRevoked)
                .Where(s => s.CreatedAt < DateTime.UtcNow.AddDays(-30)) // Keep for 30 days for audit
                .ToListAsync();

            if (expiredSessions.Any())
            {
                _context.Sessions.RemoveRange(expiredSessions);
                await _context.SaveChangesAsync();

                await _auditLogService.LogActionAsync(0, "EXPIRED_SESSIONS_CLEANED", $"Count: {expiredSessions.Count}");
            }
        }

        // Advanced session features
        public async Task<bool> ForceLogoutUserAsync(int userId, string reason)
        {
            var activeSessions = await GetActiveSessionsAsync(userId);

            foreach (var session in activeSessions)
            {
                session.IsRevoked = true;
            }

            await _context.SaveChangesAsync();
            await _auditLogService.LogActionAsync(userId, "FORCE_LOGOUT", reason);

            return activeSessions.Any();
        }

        public async Task<Dictionary<string, object>> GetSessionAnalyticsAsync(int userId)
        {
            var analytics = new Dictionary<string, object>();

            var activeSessions = await GetActiveSessionsAsync(userId);
            var recentLogins = await _context.LoginAttempts
                .Where(la => la.UserId == userId && la.AttemptTime > DateTime.UtcNow.AddDays(-30))
                .ToListAsync();

            analytics["activeSessionsCount"] = activeSessions.Count;
            analytics["uniqueDevicesCount"] = activeSessions.Select(s => s.DeviceFingerprint).Distinct().Count();
            analytics["uniqueLocationsCount"] = activeSessions.Select(s => s.Country).Distinct().Count();
            analytics["totalLoginsLast30Days"] = recentLogins.Count(la => la.IsSuccessful);
            analytics["failedLoginsLast30Days"] = recentLogins.Count(la => !la.IsSuccessful);
            analytics["lastLoginTime"] = recentLogins.Where(la => la.IsSuccessful)
                .OrderByDescending(la => la.AttemptTime)
                .FirstOrDefault()?.AttemptTime;

            return analytics;
        }
    }

    // Helper class for IP geolocation API response
    public class IpApiResponse
    {
        public string status { get; set; }
        public string country { get; set; }
        public string city { get; set; }
    }
}
