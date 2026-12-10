using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Security;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly IAuditLogService _auditLogService;

        public AuthService(AppDbContext context, JwtTokenGenerator jwtTokenGenerator, IAuditLogService auditLogService)
        {
            _context = context;
            _jwtTokenGenerator = jwtTokenGenerator;
            _auditLogService = auditLogService;
        }

        // ========================================
        // USER REGISTRATION & BASIC AUTHENTICATION
        // ========================================

        /// <summary>
        /// Register new user with role assignment and SESSION creation
        /// </summary>
        public async Task<TokenResponse> RegisterAsync(RegisterRequest request)
        {
            try
            {
                // Check if email already exists
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (existingUser != null)
                    throw new Exception("Email already exists.");

                // Get or create role with proper fields
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName.ToLower() == request.Role.ToLower());
                if (role == null)
                {
                    role = new Role
                    {
                        RoleName = request.Role.ToLower(),
                        Description = $"{request.Role} Role",
                        Level = request.Role.ToLower() switch
                        {
                            "admin" => 1,
                            "supervisor" => 2,
                            "worker" => 3,
                            "consumer" => 4,
                            _ => 4
                        },
                        CanImpersonate = request.Role.ToLower() == "admin" || request.Role.ToLower() == "supervisor",
                        IsAutoAssignable = request.Role.ToLower() == "worker" || request.Role.ToLower() == "consumer",
                        ParentRoleId = null,
                        MinTenureDays = null,
                        MinPerformanceScore = null
                    };
                    _context.Roles.Add(role);
                    await _context.SaveChangesAsync(); // Save role first
                }

                // Create new user with all required fields
                var newUser = new User
                {
                    FullName = request.FullName,
                    Email = request.Email,
                    Phone = request.Phone,
                    PasswordHash = PasswordHasher.HashPassword(request.Password),
                    // Add missing required fields
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    HireDate = DateTime.UtcNow,
                    PerformanceScore = 0,
                    FailedLoginAttempts = 0,
                    LastLoginAt = null,
                    LastPasswordChangeAt = DateTime.UtcNow,
                    // Security fields
                    PreviousPasswordHash = null,
                    SecondPreviousPasswordHash = null,
                    LockedUntil = null,
                    SecurityQuestion = null,
                    SecurityAnswerHash = null,
                    LastPerformanceUpdate = DateTime.UtcNow
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync(); // Save user first

                // Assign role to user
                var userRole = new UserRole
                {
                    UserId = newUser.UserId,
                    RoleId = role.RoleId
                };
                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync(); // Save user role

                // Log registration
                await _auditLogService.LogActionAsync(newUser.UserId, "USER_REGISTERED");

                // Generate JWT token and create session
                var token = _jwtTokenGenerator.GenerateTokenWithRole(newUser, request.Role);
                await CreateSessionAsync(newUser.UserId, token);

                return new TokenResponse
                {
                    Token = token,
                    UserId = newUser.UserId,
                    FullName = newUser.FullName,
                    Email = newUser.Email,
                    Role = request.Role,
                    RedirectUrl = GetRedirectUrl(request.Role)
                };
            }
            catch (Exception ex)
            {
                // Better error handling for debugging
                throw new Exception($"Registration failed: {ex.Message}\nInner Exception: {ex.InnerException?.Message}");
            }
        }

        /// <summary>
        /// Standard login with password verification and SESSION creation
        /// </summary>
        public async Task<TokenResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                // Find user by email
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
                if (user == null)
                    throw new Exception("Invalid credentials.");

                // Verify password
                if (!PasswordHasher.VerifyPassword(request.Password, user.PasswordHash))
                    throw new Exception("Invalid credentials.");

                // Check if user has the requested role
                var userRole = await _context.UserRoles
                    .Include(ur => ur.Role)
                    .FirstOrDefaultAsync(ur => ur.UserId == user.UserId && ur.Role.RoleName.ToLower() == request.Role.ToLower());

                if (userRole == null)
                    throw new Exception($"User does not have {request.Role} role.");

                // Update last login time
                user.LastLoginAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Log login attempt
                await _auditLogService.LogActionAsync(user.UserId, "LOGIN_ATTEMPT");

                // Generate JWT token and create session
                var safeRole = string.IsNullOrEmpty(request.Role) ? "consumer" : request.Role;
                var token = _jwtTokenGenerator.GenerateTokenWithRole(user, safeRole);
                await CreateSessionAsync(user.UserId, token);

                // Log successful login
                await _auditLogService.LogActionAsync(user.UserId, "LOGIN_SUCCESS");

                return new TokenResponse
                {
                    Token = token,
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = request.Role,
                    RedirectUrl = GetRedirectUrl(request.Role)
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Login failed: {ex.Message}");
            }
        }

        // ========================================
        // JWT TOKEN MANAGEMENT (ROTATION & REVOCATION)
        // ========================================

        /// <summary>
        /// Create new session entry for JWT token tracking
        /// </summary>
        private async Task CreateSessionAsync(int userId, string token)
        {
            var session = new Session
            {
                UserId = userId,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                LastActivity = DateTime.UtcNow,
                IsRevoked = false,
                // Add required fields for enhanced Session model
                DeviceFingerprint = "web-browser",
                IpAddress = "127.0.0.1",
                UserAgent = "CleanSyncPro-WebApp",
                Country = "Local",
                City = "Local"
            };

            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Refresh JWT token - creates new token and revokes old session
        /// </summary>
        public async Task<string> RefreshTokenAsync(string currentToken)
        {
            try
            {
                var principal = _jwtTokenGenerator.GetPrincipalFromToken(currentToken);
                var userId = int.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var role = principal.FindFirst(ClaimTypes.Role)?.Value;

                // Find current session
                var session = await _context.Sessions
                    .FirstOrDefaultAsync(s => s.Token == currentToken && s.UserId == userId && !s.IsRevoked);

                if (session == null)
                    throw new Exception("Invalid session");

                if (session.ExpiresAt < DateTime.UtcNow)
                    throw new Exception("Token expired");

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    throw new Exception("User not found");

                // Generate NEW JWT token (this is the rotation)
                var newToken = _jwtTokenGenerator.GenerateTokenWithRole(user, role);

                // Revoke old session and create new one
                session.IsRevoked = true;
                await CreateSessionAsync(userId, newToken);

                await _auditLogService.LogActionAsync(userId, "TOKEN_ROTATED");
                return newToken;
            }
            catch (Exception ex)
            {
                throw new Exception($"Token refresh failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Revoke JWT token - marks session as revoked for logout
        /// </summary>
        public async Task RevokeTokenAsync(string token)
        {
            var session = await _context.Sessions.FirstOrDefaultAsync(s => s.Token == token && !s.IsRevoked);
            if (session != null)
            {
                session.IsRevoked = true;
                await _context.SaveChangesAsync();
                await _auditLogService.LogActionAsync(session.UserId, "TOKEN_REVOKED");
            }
        }

        /// <summary>
        /// Validate JWT token against session database
        /// </summary>
        public async Task<bool> IsTokenValidAsync(string token)
        {
            return await _context.Sessions.AnyAsync(s =>
                s.Token == token &&
                !s.IsRevoked &&
                s.ExpiresAt > DateTime.UtcNow);
        }

        // ========================================
        // MULTI-FACTOR AUTHENTICATION (MFA) - OTP
        // ========================================

        /// <summary>
        /// Send OTP via SMS/Email with rate limiting
        /// </summary>
        public async Task<string> SendOtpAsync(OtpRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
                throw new Exception("User not found.");

            // Check rate limiting (max 3 OTPs per 15 minutes)
            var recentOtps = await _context.OtpTokens
                .Where(o => o.UserId == user.UserId && o.ExpiresAt > DateTime.UtcNow.AddMinutes(-15))
                .CountAsync();

            if (recentOtps >= 3)
                throw new Exception("Too many OTP requests. Please wait 15 minutes.");

            // Generate 6-digit OTP
            var otpCode = GenerateOtpCode();

            // Save OTP to database
            var otpToken = new OtpToken
            {
                UserId = user.UserId,
                Code = otpCode,
                ExpiresAt = DateTime.UtcNow.AddMinutes(5)
            };

            _context.OtpTokens.Add(otpToken);
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(user.UserId, "OTP_GENERATED", request.OtpType);
            return otpCode;
        }

        /// <summary>
        /// Verify OTP and login with SESSION creation
        /// </summary>
        public async Task<TokenResponse> VerifyOtpAndLoginAsync(VerifyOtpRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
                throw new Exception("User not found.");

            // Find valid OTP
            var validOtp = await _context.OtpTokens
                .Where(o => o.UserId == user.UserId &&
                           o.Code == request.OtpCode &&
                           o.ExpiresAt > DateTime.UtcNow)
                .FirstOrDefaultAsync();

            if (validOtp == null)
                throw new Exception("Invalid or expired OTP.");

            // Remove used OTP
            _context.OtpTokens.Remove(validOtp);

            // Check if user has the requested role
            var userRole = await _context.UserRoles
                .Include(ur => ur.Role)
                .FirstOrDefaultAsync(ur => ur.UserId == user.UserId && ur.Role.RoleName.ToLower() == request.Role.ToLower());

            if (userRole == null)
                throw new Exception($"User does not have {request.Role} role.");

            // Register device if fingerprint provided
            if (!string.IsNullOrEmpty(request.DeviceFingerprint))
            {
                await RegisterDeviceAsync(user.UserId, request.DeviceFingerprint);
            }

            await _context.SaveChangesAsync();

            // Log successful OTP verification
            await _auditLogService.LogActionAsync(user.UserId, "OTP_VERIFIED_SUCCESS");

            // Generate JWT token and create session
            var token = _jwtTokenGenerator.GenerateTokenWithRole(user, request.Role);
            await CreateSessionAsync(user.UserId, token);

            return new TokenResponse
            {
                Token = token,
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = request.Role,
                RedirectUrl = GetRedirectUrl(request.Role)
            };
        }

        // ========================================
        // MULTI-FACTOR AUTHENTICATION (MFA) - TOTP
        // ========================================

        /// <summary>
        /// Setup TOTP authenticator with QR code and secret key
        /// </summary>
        public async Task<SetupTotpResponse> SetupTotpAsync(SetupTotpRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
                throw new Exception("User not found.");

            // Generate secret key
            var secretKey = TotpAuthenticator.GenerateSecretKey();

            // Remove existing TOTP setup (if any)
            var existingTotp = await _context.TotpSettings.FirstOrDefaultAsync(t => t.UserId == user.UserId);
            if (existingTotp != null)
            {
                _context.TotpSettings.Remove(existingTotp);
                await _context.SaveChangesAsync();
            }

            // Create new TOTP settings (disabled until verified)
            var totpSettings = new TotpSettings
            {
                UserId = user.UserId,
                SecretKey = secretKey,
                IsEnabled = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.TotpSettings.Add(totpSettings);
            await _context.SaveChangesAsync();

            // Generate QR code URI
            var qrCodeUri = TotpAuthenticator.GenerateQrCodeUri(user.Email, "CleanSyncPro", secretKey);

            // Generate current TOTP code for testing
            var currentTotpCode = TotpAuthenticator.GenerateCode(secretKey);

            await _auditLogService.LogActionAsync(user.UserId, "TOTP_SETUP_INITIATED");

            return new SetupTotpResponse
            {
                SecretKey = secretKey,
                QrCodeUri = qrCodeUri,
                ManualEntryCode = secretKey.Replace("=", ""),
                Message = "Scan the QR code with your authenticator app, then verify with a code to enable TOTP.",
                CurrentTotpCode = currentTotpCode,
                TestingNote = $"For testing: Use the current TOTP code: {currentTotpCode} (changes every 30 seconds)"
            };
        }

        /// <summary>
        /// Enable TOTP after verification with authenticator code
        /// </summary>
        public async Task<bool> EnableTotpAsync(int userId, string totpCode)
        {
            var totpSettings = await _context.TotpSettings.FirstOrDefaultAsync(t => t.UserId == userId);
            if (totpSettings == null)
                throw new Exception("TOTP not set up. Please set up TOTP first.");

            // Verify the TOTP code using the actual secret key
            if (!TotpAuthenticator.VerifyCode(totpSettings.SecretKey, totpCode))
            {
                // For testing, also show what the current valid code should be
                var currentValidCode = TotpAuthenticator.GenerateCode(totpSettings.SecretKey);
                throw new Exception($"Invalid TOTP code. Current valid code is: {currentValidCode}");
            }

            // Enable TOTP
            totpSettings.IsEnabled = true;
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(userId, "TOTP_ENABLED");
            return true;
        }

        /// <summary>
        /// Login using TOTP authenticator code with SESSION creation
        /// </summary>
        public async Task<TokenResponse> VerifyTotpAndLoginAsync(VerifyTotpRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user == null)
                throw new Exception("User not found.");

            var totpSettings = await _context.TotpSettings.FirstOrDefaultAsync(t => t.UserId == user.UserId && t.IsEnabled);
            if (totpSettings == null)
                throw new Exception("TOTP not enabled for this user.");

            // Verify TOTP code using real algorithm
            if (!TotpAuthenticator.VerifyCode(totpSettings.SecretKey, request.TotpCode))
            {
                // For testing, show what the current valid code should be
                var currentValidCode = TotpAuthenticator.GenerateCode(totpSettings.SecretKey);
                throw new Exception($"Invalid TOTP code. Current valid code is: {currentValidCode}");
            }

            // Check if user has the requested role
            var userRole = await _context.UserRoles
                .Include(ur => ur.Role)
                .FirstOrDefaultAsync(ur => ur.UserId == user.UserId && ur.Role.RoleName.ToLower() == request.Role.ToLower());

            if (userRole == null)
                throw new Exception($"User does not have {request.Role} role.");

            // Register device if fingerprint provided
            if (!string.IsNullOrEmpty(request.DeviceFingerprint))
            {
                await RegisterDeviceAsync(user.UserId, request.DeviceFingerprint);
            }

            await _auditLogService.LogActionAsync(user.UserId, "TOTP_LOGIN_SUCCESS");

            // Generate JWT token and create session
            var token = _jwtTokenGenerator.GenerateTokenWithRole(user, request.Role);
            await CreateSessionAsync(user.UserId, token);

            return new TokenResponse
            {
                Token = token,
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = request.Role,
                RedirectUrl = GetRedirectUrl(request.Role)
            };
        }

        /// <summary>
        /// Check if TOTP is enabled for user
        /// </summary>
        public async Task<bool> IsTotpEnabledAsync(int userId)
        {
            return await _context.TotpSettings.AnyAsync(t => t.UserId == userId && t.IsEnabled);
        }

        /// <summary>
        /// Disable TOTP (requires password confirmation)
        /// </summary>
        public async Task<bool> DisableTotpAsync(int userId, string currentPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found.");

            // Verify current password
            if (!PasswordHasher.VerifyPassword(currentPassword, user.PasswordHash))
                throw new Exception("Invalid password.");

            var totpSettings = await _context.TotpSettings.FirstOrDefaultAsync(t => t.UserId == userId);
            if (totpSettings != null)
            {
                _context.TotpSettings.Remove(totpSettings);
                await _context.SaveChangesAsync();
                await _auditLogService.LogActionAsync(userId, "TOTP_DISABLED");
            }

            return true;
        }

        // ========================================
        // BACKUP CODE SYSTEM
        // ========================================

        /// <summary>
        /// Generate 8 encrypted backup codes for emergency access
        /// </summary>
        public async Task<List<string>> GenerateBackupCodesAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                throw new Exception("User not found.");

            // Remove existing backup codes
            var existingCodes = await _context.BackupCodes.Where(bc => bc.UserId == userId).ToListAsync();
            _context.BackupCodes.RemoveRange(existingCodes);

            // Generate 8 backup codes
            var backupCodes = new List<string>();
            for (int i = 0; i < 8; i++)
            {
                var code = GenerateBackupCode();
                backupCodes.Add(code);

                var backupCode = new BackupCode
                {
                    UserId = userId,
                    Code = PasswordHasher.HashPassword(code) // Store hashed version
                };
                _context.BackupCodes.Add(backupCode);
            }

            await _context.SaveChangesAsync();
            await _auditLogService.LogActionAsync(userId, "BACKUP_CODES_GENERATED");

            return backupCodes; // Return plain codes to user (only time they'll see them)
        }

        /// <summary>
        /// Verify backup code and remove it after use (one-time use)
        /// </summary>
        public async Task<bool> VerifyBackupCodeAsync(int userId, string backupCode)
        {
            var storedCodes = await _context.BackupCodes.Where(bc => bc.UserId == userId).ToListAsync();

            foreach (var storedCode in storedCodes)
            {
                if (PasswordHasher.VerifyPassword(backupCode, storedCode.Code))
                {
                    // Remove used backup code (one-time use)
                    _context.BackupCodes.Remove(storedCode);
                    await _context.SaveChangesAsync();
                    await _auditLogService.LogActionAsync(userId, "BACKUP_CODE_USED");
                    return true;
                }
            }

            return false;
        }

        // ========================================
        // DEVICE FINGERPRINTING & TRUST MANAGEMENT
        // ========================================

        /// <summary>
        /// Register trusted device with fingerprint
        /// </summary>
        public async Task<bool> RegisterDeviceAsync(int userId, string deviceFingerprint)
        {
            var existingDevice = await _context.DeviceFingerprints
                .FirstOrDefaultAsync(df => df.UserId == userId && df.Fingerprint == deviceFingerprint);

            if (existingDevice != null)
                return true; // Already registered

            var device = new DeviceFingerprint
            {
                UserId = userId,
                Fingerprint = deviceFingerprint
            };

            _context.DeviceFingerprints.Add(device);
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(userId, "DEVICE_REGISTERED", deviceFingerprint);
            return true;
        }

        /// <summary>
        /// Check if device is trusted for user
        /// </summary>
        public async Task<bool> IsDeviceTrustedAsync(int userId, string deviceFingerprint)
        {
            return await _context.DeviceFingerprints
                .AnyAsync(df => df.UserId == userId && df.Fingerprint == deviceFingerprint);
        }

        // ========================================
        // HELPER METHODS
        // ========================================

        /// <summary>
        /// Generate secure 6-digit OTP code
        /// </summary>
        private string GenerateOtpCode()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            var code = BitConverter.ToUInt32(bytes, 0) % 1000000;
            return code.ToString("D6");
        }

        /// <summary>
        /// Generate secure 8-character backup code
        /// </summary>
        private string GenerateBackupCode()
        {
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[6];
            rng.GetBytes(bytes);
            var base64 = Convert.ToBase64String(bytes).Replace("+", "").Replace("/", "").Replace("=", "");

            // Ensure we have enough characters before taking substring
            while (base64.Length < 8)
            {
                rng.GetBytes(bytes);
                base64 = Convert.ToBase64String(bytes).Replace("+", "").Replace("/", "").Replace("=", "");
            }

            return base64[..8].ToUpper();
        }

        /// <summary>
        /// Get redirect URL based on user role
        /// </summary>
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

        /// <summary>
        /// Get user role from database
        /// </summary>
        private async Task<string> GetUserRoleAsync(int userId)
        {
            var userRole = await _context.UserRoles
                .Include(ur => ur.Role)
                .FirstOrDefaultAsync(ur => ur.UserId == userId);

            return userRole?.Role?.RoleName ?? "consumer";
        }
    }
}
