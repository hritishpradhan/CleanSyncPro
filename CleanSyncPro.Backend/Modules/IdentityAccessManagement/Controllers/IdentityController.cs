using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Security;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Controllers
{
    [ApiController]
    [Route("api/identity")]
    public class IdentityController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly AppDbContext _context;
        private readonly JwtTokenGenerator _jwtTokenGenerator;

        public IdentityController(IAuthService authService, AppDbContext context, JwtTokenGenerator jwtTokenGenerator)
        {
            _authService = authService;
            _context = context;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        // User registration and basic authentication
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var response = await _authService.RegisterAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var response = await _authService.LoginAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        // JWT token management for rotation and security
        [HttpPost("refresh-token")]
        [Authorize]
        public async Task<IActionResult> RefreshToken()
        {
            try
            {
                var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                if (authHeader == null || !authHeader.StartsWith("Bearer "))
                    return Unauthorized(new { message = "Invalid authorization header" });

                var currentToken = authHeader.Substring("Bearer ".Length).Trim();
                var newToken = await _authService.RefreshTokenAsync(currentToken);

                return Ok(new { token = newToken, message = "Token refreshed successfully" });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var authHeader = Request.Headers["Authorization"].FirstOrDefault();
                if (authHeader != null && authHeader.StartsWith("Bearer "))
                {
                    var currentToken = authHeader.Substring("Bearer ".Length).Trim();
                    await _authService.RevokeTokenAsync(currentToken);
                }

                return Ok(new { message = "Logged out successfully - token revoked" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Multi-factor authentication with OTP
        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] OtpRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var otpCode = await _authService.SendOtpAsync(request);
                return Ok(new { message = "OTP sent successfully", success = true, otp = otpCode });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var response = await _authService.VerifyOtpAndLoginAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        // TOTP authenticator app integration
        [HttpPost("setup-totp")]
        public async Task<IActionResult> SetupTotp([FromBody] SetupTotpRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var response = await _authService.SetupTotpAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("enable-totp")]
        [Authorize]
        public async Task<IActionResult> EnableTotp([FromBody] EnableTotpRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _authService.EnableTotpAsync(userId, request.TotpCode);

                return Ok(new { message = "TOTP enabled successfully", success = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("verify-totp")]
        public async Task<IActionResult> VerifyTotp([FromBody] VerifyTotpRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var response = await _authService.VerifyTotpAndLoginAsync(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpGet("totp-status")]
        [Authorize]
        public async Task<IActionResult> GetTotpStatus()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var isEnabled = await _authService.IsTotpEnabledAsync(userId);
                return Ok(new { totpEnabled = isEnabled });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("disable-totp")]
        [Authorize]
        public async Task<IActionResult> DisableTotp([FromBody] DisableTotpRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var result = await _authService.DisableTotpAsync(userId, request.CurrentPassword);
                return Ok(new { message = "TOTP disabled successfully", success = result });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Backup codes for emergency access
        [HttpPost("generate-backup-codes")]
        [Authorize]
        public async Task<IActionResult> GenerateBackupCodes()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var backupCodes = await _authService.GenerateBackupCodesAsync(userId);

                return Ok(new BackupCodeResponse
                {
                    BackupCodes = backupCodes,
                    Message = "Please save these backup codes in a secure location. They will not be shown again."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("login-backup-code")]
        public async Task<IActionResult> LoginWithBackupCode([FromBody] LoginBackupCodeRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user == null)
                    return Unauthorized(new { message = "Invalid credentials" });

                var isValidBackupCode = await _authService.VerifyBackupCodeAsync(user.UserId, request.BackupCode);
                if (!isValidBackupCode)
                    return Unauthorized(new { message = "Invalid backup code" });

                // Check role
                var userRole = await _context.UserRoles
                    .Include(ur => ur.Role)
                    .FirstOrDefaultAsync(ur => ur.UserId == user.UserId && ur.Role.RoleName.ToLower() == request.Role.ToLower());

                if (userRole == null)
                    return Unauthorized(new { message = $"User does not have {request.Role} role" });

                // Generate token and create session
                var token = _jwtTokenGenerator.GenerateTokenWithRole(user, request.Role);

                return Ok(new TokenResponse
                {
                    Token = token,
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = request.Role,
                    RedirectUrl = GetRedirectUrl(request.Role)
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Device fingerprinting and trust management
        [HttpPost("register-device")]
        public async Task<IActionResult> RegisterDevice([FromBody] RegisterDeviceRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                var result = await _authService.RegisterDeviceAsync(user.UserId, request.DeviceFingerprint);
                return Ok(new { success = result, message = "Device registered successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("check-device")]
        public async Task<IActionResult> CheckDevice([FromBody] CheckDeviceRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                var isTrusted = await _authService.IsDeviceTrustedAsync(user.UserId, request.DeviceFingerprint);

                return Ok(new
                {
                    isTrusted = isTrusted,
                    message = isTrusted ? "Device is trusted" : "Device is not trusted"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("my-devices")]
        [Authorize]
        public async Task<IActionResult> GetMyDevices()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var devices = await _context.DeviceFingerprints
                    .Where(df => df.UserId == userId)
                    .Join(_context.Sessions,
                          df => df.UserId,
                          s => s.UserId,
                          (df, s) => new { df.Fingerprint, s.IpAddress })
                    .GroupBy(x => x.Fingerprint)
                    .Select(g => new {
                        fingerprint = g.Key,
                        ipAddress = g.FirstOrDefault().IpAddress
                    })
                    .ToListAsync();

                return Ok(new { devices = devices });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        // Helper method for role-based redirects
        private string GetRedirectUrl(string role)
        {
            return role.ToLower() switch
            {
                "consumer" => "/Dashboard",
                "worker" => "/WorkerDashboard",
                "admin" => "/Dashboard/Admin",
                _ => "/Dashboard"
            };
        }
    }
}
