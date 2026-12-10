namespace CleanSyncPro.Frontend.Models.IdentityAccessManagement
{
    // ───────────── TOKEN & SESSION ─────────────
    public class TokenResponse
    {
        public string Token { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string RedirectUrl { get; set; } = string.Empty;
        public string? Phone { get; set; }
    }

    public class ResetTokenResponse
    {
        public string ResetToken { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class AccountStatusResponse
    {
        public int UserId { get; set; }
        public bool IsAccountLocked { get; set; }
        public bool IsUnderSecurityReview { get; set; }
        public int UnresolvedAlertsCount { get; set; }
        public string SecurityStatus { get; set; } = string.Empty;
    }

    public class ActiveSessionsResponse
    {
        public List<SessionInfo> Sessions { get; set; } = new();
        public int Count { get; set; }
    }

    public class SessionInfo
    {
        public int SessionId { get; set; }
        public string IpAddress { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime LastActivity { get; set; }
        public bool IsActive { get; set; }
    }

    // ───────────── OTP & MFA ─────────────
    public class OtpResponse
    {
        public string Message { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string Otp { get; set; } = string.Empty;
    }

    public class SetupTotpResponse
    {
        public string SecretKey { get; set; } = string.Empty;
        public string QrCodeUri { get; set; } = string.Empty;
        public string ManualEntryCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string CurrentTotpCode { get; set; } = string.Empty;
        public string TestingNote { get; set; } = string.Empty;
    }

    public class TotpStatusResponse { public bool TotpEnabled { get; set; } }

    public class BackupCodeResponse
    {
        public List<string> BackupCodes { get; set; } = new();
        public string Message { get; set; } = string.Empty;
    }

    public class DeviceCheckResponse
    {
        public bool IsTrusted { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class MyDevicesResponse { public List<string> Devices { get; set; } = new(); }

    // ───────────── PASSWORD & SECURITY ─────────────
    public class PasswordHistoryResponse { public List<PasswordHistoryItem> PasswordHistory { get; set; } = new(); }

    public class PasswordHistoryItem
    {
        public DateTime CreatedAt { get; set; }
        public bool IsBreached { get; set; }
        public DateTime? BreachDetectedAt { get; set; }
    }

    public class PasswordBreachResponse
    {
        public bool IsBreached { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class SecurityQuestionResponse
    {
        public string Question { get; set; } = string.Empty;
        public bool HasSecurityQuestion { get; set; }
    }

    public class SecurityAnswerResponse
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class SecurityAlertsResponse
    {
        public List<SecurityAlert> Alerts { get; set; } = new();
        public int Count { get; set; }
    }

    public class SecurityAlert
    {
        public int SecurityAlertId { get; set; }
        public string AlertType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime AlertTime { get; set; }
        public bool IsResolved { get; set; }
    }

    public class SecurityAnalyticsResponse
    {
        public int UserId { get; set; }
        public Dictionary<string, object> Analytics { get; set; } = new();
    }

    // ───────────── ADMIN & ROLES ─────────────
    public class RoleHierarchyResponse { public List<RoleItem> Roles { get; set; } = new(); }
    public class RoleDistributionResponse { public Dictionary<string, int> RoleDistribution { get; set; } = new(); }

    public class RoleItem
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Level { get; set; }
    }

    public class UsersInRoleResponse
    {
        public List<UserInRole> Users { get; set; } = new();
        public int Count { get; set; }
    }

    public class UserInRole
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    // ───────────── USER DIRECTORY ─────────────
    public class PaginatedResponse<T>
    {
        public List<T> Data { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
    }

    public class UserDirectoryItem
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsAccountLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public List<string> Roles { get; set; } = new();
        public int TenureDays { get; set; }
        public decimal PerformanceScore { get; set; }
    }

    public class UserDetailResponse
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsAccountLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime? LastPasswordChangeAt { get; set; }
        public DateTime HireDate { get; set; }
        public decimal PerformanceScore { get; set; }
        public int FailedLoginAttempts { get; set; }
        public DateTime? LockedUntil { get; set; }
        public List<UserRoleInfo> Roles { get; set; } = new();
        public int TenureDays { get; set; }
        public bool HasSecurityQuestion { get; set; }
    }

    public class UserRoleInfo
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Level { get; set; }
    }

    public class UserPermissionsResponse
    {
        public int UserId { get; set; }
        public List<PermissionItem> Permissions { get; set; } = new();
        public int Count { get; set; }
    }

    public class PermissionItem
    {
        public int PermissionId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Module { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
    }

    public class UserSessionsResponse
    {
        public int UserId { get; set; }
        public List<SessionInfo> Sessions { get; set; } = new();
        public int Count { get; set; }
    }

    public class UserSecurityAlertsResponse
    {
        public int UserId { get; set; }
        public List<SecurityAlert> Alerts { get; set; } = new();
        public int Count { get; set; }
    }

    public class UserSearchResult
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsAccountLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TenureDays { get; set; }
        public decimal PerformanceScore { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    // ───────────── SCHEDULING ─────────────
    public class AvailabilityResponse
    {
        public bool IsAvailable { get; set; }
        public string Message { get; set; } = string.Empty;
        public DateTime? NextAvailableSlot { get; set; }
    }
}
