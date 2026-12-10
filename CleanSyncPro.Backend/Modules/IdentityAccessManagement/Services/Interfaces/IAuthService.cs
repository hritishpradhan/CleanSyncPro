using CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces
{
    public interface IAuthService
    {
        // User registration and basic authentication
        Task<TokenResponse> RegisterAsync(RegisterRequest request);
        Task<TokenResponse> LoginAsync(LoginRequest request);

        // JWT token management for rotation and revocation
        Task<string> RefreshTokenAsync(string currentToken);
        Task RevokeTokenAsync(string token);
        Task<bool> IsTokenValidAsync(string token);

        // Multi-factor authentication with OTP
        Task<string> SendOtpAsync(OtpRequest request);
        Task<TokenResponse> VerifyOtpAndLoginAsync(VerifyOtpRequest request);

        // TOTP authenticator app integration
        Task<SetupTotpResponse> SetupTotpAsync(SetupTotpRequest request);
        Task<bool> EnableTotpAsync(int userId, string totpCode);
        Task<TokenResponse> VerifyTotpAndLoginAsync(VerifyTotpRequest request);
        Task<bool> IsTotpEnabledAsync(int userId);
        Task<bool> DisableTotpAsync(int userId, string currentPassword);

        // Backup codes for emergency access
        Task<List<string>> GenerateBackupCodesAsync(int userId);
        Task<bool> VerifyBackupCodeAsync(int userId, string backupCode);

        // Device fingerprinting and trust management
        Task<bool> RegisterDeviceAsync(int userId, string deviceFingerprint);
        Task<bool> IsDeviceTrustedAsync(int userId, string deviceFingerprint);
    }
}
