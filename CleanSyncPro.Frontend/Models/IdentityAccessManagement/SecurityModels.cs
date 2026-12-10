using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Frontend.Models.IdentityAccessManagement
{
    public class SecurityModels
    {
        // Password Management Models
        public class ChangePasswordRequest
        {
            [Required]
            public string CurrentPassword { get; set; } = string.Empty;

            [Required]
            [MinLength(6)]
            public string NewPassword { get; set; } = string.Empty;
        }

        public class PasswordBreachResponse
        {
            public bool IsBreached { get; set; }
            public string Message { get; set; } = string.Empty;
            public int BreachCount { get; set; }
        }

        public class PasswordHistoryResponse
        {
            public List<PasswordHistoryItem> PasswordHistory { get; set; } = new();
            public int TotalCount { get; set; }
        }

        public class PasswordHistoryItem
        {
            public DateTime CreatedAt { get; set; }
            public bool IsBreached { get; set; }
            public string Source { get; set; } = string.Empty;
        }

        // Account Status Models
        public class AccountStatusResponse
        {
            public bool IsAccountLocked { get; set; }
            public bool IsUnderSecurityReview { get; set; }
            public int UnresolvedAlertsCount { get; set; }
            public DateTime LastLoginAt { get; set; }
            public bool TwoFactorEnabled { get; set; }
            public string SecurityLevel { get; set; } = string.Empty;
        }

        // Session Management Models
        public class ActiveSessionsResponse
        {
            public List<SessionItem> Sessions { get; set; } = new();
            public int Count { get; set; }
            public int TotalSessions { get; set; }
        }

        public class SessionItem
        {
            public int SessionId { get; set; }
            public string IpAddress { get; set; } = string.Empty;
            public string Location { get; set; } = string.Empty;
            public DateTime LastActivity { get; set; }
            public bool IsActive { get; set; }
            public string DeviceInfo { get; set; } = string.Empty;
            public bool IsCurrentSession { get; set; }
        }

        // Security Alerts Models
        public class SecurityAlertsResponse
        {
            public List<SecurityAlert> Alerts { get; set; } = new();
            public int UnresolvedCount { get; set; }
            public int TotalCount { get; set; }
        }

        public class SecurityAlert
        {
            public int SecurityAlertId { get; set; }
            public string AlertType { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public DateTime AlertTime { get; set; }
            public string IpAddress { get; set; } = string.Empty;
            public string Location { get; set; } = string.Empty;
            public bool IsResolved { get; set; }
            public string Severity { get; set; } = string.Empty;
        }

        // Device Management Models
        public class MyDevicesResponse
        {
            public List<string> Devices { get; set; } = new();
            public int TrustedDeviceCount { get; set; }
        }

        public class RegisterDeviceRequest
        {
            public string Email { get; set; } = string.Empty;
            public string DeviceFingerprint { get; set; } = string.Empty;
        }

        // TOTP Management Models
        public class TotpStatusResponse
        {
            public bool IsEnabled { get; set; }
            public string BackupCodesRemaining { get; set; } = string.Empty;
            public DateTime? LastUsed { get; set; }
        }

        public class SetupTotpResponse
        {
            public string SecretKey { get; set; } = string.Empty;
            public string ManualEntryCode { get; set; } = string.Empty;
            public string QrCodeUri { get; set; } = string.Empty;
        }

        public class BackupCodeResponse
        {
            public List<string> BackupCodes { get; set; } = new();
            public int CodeCount { get; set; }
            public DateTime GeneratedAt { get; set; }
        }

        // Emergency Lockdown Models
        public class EmergencyLockdownRequest
        {
            public string Reason { get; set; } = string.Empty;
            public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        }

        // Security Analytics Models (Admin Only)
        public class SecurityAnalyticsResponse
        {
            public int TotalUsers { get; set; }
            public int ActiveSessions { get; set; }
            public int SecurityAlertsToday { get; set; }
            public int FailedLoginAttempts { get; set; }
            public List<SecurityMetric> Metrics { get; set; } = new();
        }

        public class SecurityMetric
        {
            public string MetricName { get; set; } = string.Empty;
            public string Value { get; set; } = string.Empty;
            public string Trend { get; set; } = string.Empty;
        }

        // Connectivity Test Models
        public class ConnectivityTestResult
        {
            public bool Success { get; set; }
            public string ServiceName { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
            public TimeSpan ResponseTime { get; set; }
        }

        // Generic Response Models
        public class ApiResponse<T>
        {
            public bool Success { get; set; }
            public T? Data { get; set; }
            public string Error { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
        }

        public class ApiResponse
        {
            public bool Success { get; set; }
            public string Error { get; set; } = string.Empty;
            public string Message { get; set; } = string.Empty;
        }

        // Additional Security Models for Complete Functionality
        public class SecurityQuestionResponse
        {
            public string Question { get; set; } = string.Empty;
            public bool HasSecurityQuestion { get; set; }
        }

        public class SecurityAnswerResponse
        {
            public bool IsCorrect { get; set; }
            public string Message { get; set; } = string.Empty;
        }

        public class DeviceCheckResponse
        {
            public bool IsTrusted { get; set; }
            public bool RequiresVerification { get; set; }
            public string Message { get; set; } = string.Empty;
        }

        // Token Models (if needed)
        public class TokenResponse
        {
            public string Token { get; set; } = string.Empty;
            public DateTime ExpiresAt { get; set; }
            public string RefreshToken { get; set; } = string.Empty;
            public string TokenType { get; set; } = "Bearer";
        }

        // OTP Models (if needed for security features)
        public class OtpResponse
        {
            public string Message { get; set; } = string.Empty;
            public bool Sent { get; set; }
            public string OtpCode { get; set; } = string.Empty; // For development/testing
        }
    }
}
