using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Frontend.Models.IdentityAccessManagement
{
    // ───────────── BASIC AUTH ─────────────
    public class LoginRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = string.Empty;
    }

    public class RegisterRequest
    {
        [Required] public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Phone { get; set; } = string.Empty;
        [Required] public string Password { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = string.Empty;
    }

    public class ChangePasswordRequest
    {
        [Required] public string CurrentPassword { get; set; } = string.Empty;
        [Required] public string NewPassword { get; set; } = string.Empty;
    }

    // ───────────── OTP / MFA ─────────────
    public class OtpRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string OtpType { get; set; } = "email";
    }

    public class VerifyOtpRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string OtpCode { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = string.Empty;
        public string DeviceFingerprint { get; set; } = string.Empty;
    }

    public class SetupTotpRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    }

    public class EnableTotpRequest { [Required] public string TotpCode { get; set; } = string.Empty; }
    public class DisableTotpRequest { [Required] public string CurrentPassword { get; set; } = string.Empty; }

    public class VerifyTotpRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string TotpCode { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = string.Empty;
        public string DeviceFingerprint { get; set; } = string.Empty;
    }

    public class LoginBackupCodeRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string BackupCode { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = string.Empty;
    }

    // ───────────── DEVICE TRUST ─────────────
    public class RegisterDeviceRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string DeviceFingerprint { get; set; } = string.Empty;
    }

    public class CheckDeviceRequest
    {
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string DeviceFingerprint { get; set; } = string.Empty;
    }

    // ───────────── SECURITY ─────────────
    public class CheckPasswordBreachRequest { [Required] public string Password { get; set; } = string.Empty; }

    public class SetSecurityQuestionRequest
    {
        [Required] public string Question { get; set; } = string.Empty;
        [Required] public string Answer { get; set; } = string.Empty;
    }

    public class VerifySecurityAnswerRequest { [Required] public string Answer { get; set; } = string.Empty; }
    public class EmergencyLockdownRequest { [Required] public string Reason { get; set; } = string.Empty; }

    // ───────────── ADMIN REQUESTS ─────────────
    public class ImpersonateUserRequest { public int TargetUserId { get; set; } public string Reason { get; set; } = string.Empty; }

    public class CreateRoleRequest
    {
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Level { get; set; }
        public int? ParentRoleId { get; set; }
    }

    public class LockAccountRequest { public string Reason { get; set; } = string.Empty; public int DurationMinutes { get; set; } = 30; }
    public class UnlockAccountRequest { public string Reason { get; set; } = string.Empty; }
    public class ForceLogoutRequest { public string Reason { get; set; } = string.Empty; }

    // ───────────── SEARCH / DIRECTORY ─────────────
    public class UserSearchRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
        public bool? IsActive { get; set; }
        public bool? IsLocked { get; set; }
        public DateTime? CreatedAfter { get; set; }
        public DateTime? CreatedBefore { get; set; }
        public int? MinTenureDays { get; set; }
        public decimal? MinPerformanceScore { get; set; }
        public string SortBy { get; set; } = "FullName";
        public bool SortDescending { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    // ───────────── SCHEDULING ─────────────
    public class CheckAvailabilityRequest
    {
        public DateTime RequestedDate { get; set; }
        public string ServiceType { get; set; } = string.Empty;
        public int WorkerId { get; set; }
    }
}
