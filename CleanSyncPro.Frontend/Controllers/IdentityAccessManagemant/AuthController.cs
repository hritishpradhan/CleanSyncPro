using System.Text;
using CleanSyncPro.Frontend.Services.IdentityAccessManagement;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Frontend.Controllers.IdentityAccessManagemant
{
    [Route("[controller]/[action]")]
    public class AuthController : Controller
    {
        private const string MainView = "~/Views/Home/Login.cshtml";

        private readonly IamApiService _iam;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IamApiService iam, ILogger<AuthController> logger)
        {
            _iam = iam;
            _logger = logger;
        }

        /* ═══════ SESSION HELPERS ═══════ */
        private void SSet(string k, string v) => HttpContext.Session.Set(k, Encoding.UTF8.GetBytes(v ?? ""));
        private string? SGet(string k) => HttpContext.Session.TryGetValue(k, out var b) ? Encoding.UTF8.GetString(b) : null;

        private string GetDeviceFingerprint()
        {
            var ua = Request.Headers["User-Agent"].ToString();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            return Convert.ToBase64String(Encoding.UTF8.GetBytes($"{ua}|{ip}"));
        }

        /* ═══════ MAIN ENTRY POINTS ═══════ */
        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.ShowRoleSelection = true;
            return View(MainView);
        }

        [HttpPost]
        public IActionResult SelectRole(string role)
        {
            ViewBag.SelectedRole = role;
            ViewBag.ShowRoleSelection = false;
            return View(MainView);
        }

        public IActionResult ShowLogin(string role)
        {
            ViewBag.SelectedRole = role;
            ViewBag.ShowLogin = true;
            ViewBag.ShowRoleSelection = false;
            return View(MainView);
        }

        public IActionResult ShowRegister(string role)
        {
            ViewBag.SelectedRole = role;
            ViewBag.ShowRegister = true;
            ViewBag.ShowRoleSelection = false;
            return View(MainView);
        }

        /* ═══════ LOGIN FLOW ═══════ */
        [HttpPost]
        public async Task<IActionResult> ProcessLogin(string email, string password, string role)
        {
            try
            {
                var deviceRes = await _iam.CheckDeviceAsync(new { Email = email, DeviceFingerprint = GetDeviceFingerprint() });
                var loginRes = await _iam.LoginAsync(new { Email = email, Password = password, Role = role });

                if (!loginRes.Success || loginRes.Data == null)
                {
                    ViewBag.Error = loginRes.Error;
                    ViewBag.SelectedRole = role;
                    ViewBag.ShowLogin = true;
                    return View(MainView);
                }

                if (deviceRes.Success && deviceRes.Data?.IsTrusted != true)
                {
                    var otpRes = await _iam.SendOtpAsync(new { Email = email, OtpType = "sms" });

                    if (otpRes.Success)
                    {
                        SSet("PendingLoginEmail", email);
                        SSet("PendingLoginRole", role);
                        SSet("PendingLoginToken", loginRes.Data.Token);

                        ViewBag.RequiresOtp = true;
                        ViewBag.Email = email;
                        ViewBag.Role = role;
                        ViewBag.ShowLogin = true;
                        ViewBag.GeneratedOtp = otpRes.Data?.Otp;
                        ViewBag.OtpMessage = "Verification code generated";
                        return View(MainView);
                    }
                }

                return CompleteLogin(loginRes.Data, role);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Authentication failed: " + ex.Message;
                ViewBag.SelectedRole = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOtp(string otpCode, string role, string email)
        {
            try
            {
                var cleanOtpCode = otpCode?.Replace(" ", "").Trim();

                if (string.IsNullOrEmpty(cleanOtpCode) || cleanOtpCode.Length != 6)
                {
                    ViewBag.Error = "Please enter a valid 6-digit verification code.";
                    ViewBag.RequiresOtp = true;
                    ViewBag.Email = email ?? SGet("PendingLoginEmail");
                    ViewBag.Role = role;
                    ViewBag.ShowLogin = true;
                    return View(MainView);
                }

                var res = await _iam.VerifyOtpAsync(new
                {
                    Email = email ?? SGet("PendingLoginEmail"),
                    OtpCode = cleanOtpCode,
                    Role = role,
                    OtpType = "sms",
                    DeviceFingerprint = GetDeviceFingerprint()
                });

                if (res.Success && res.Data != null) return CompleteLogin(res.Data, role);

                ViewBag.Error = res.Error;
                ViewBag.RequiresOtp = true;
                ViewBag.Email = email ?? SGet("PendingLoginEmail");
                ViewBag.Role = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "OTP verification failed: " + ex.Message;
                ViewBag.RequiresOtp = true;
                ViewBag.Email = email;
                ViewBag.Role = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ResendOtp(string email, string role)
        {
            try
            {
                var otpRes = await _iam.SendOtpAsync(new { Email = email, OtpType = "sms" });

                if (otpRes.Success)
                {
                    ViewBag.RequiresOtp = true;
                    ViewBag.Email = email;
                    ViewBag.Role = role;
                    ViewBag.ShowLogin = true;
                    ViewBag.GeneratedOtp = otpRes.Data?.Otp;
                    ViewBag.Success = "New verification code sent!";
                    return View(MainView);
                }

                ViewBag.Error = "Failed to send OTP: " + otpRes.Error;
                ViewBag.RequiresOtp = true;
                ViewBag.Email = email;
                ViewBag.Role = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Failed to resend OTP: " + ex.Message;
                ViewBag.RequiresOtp = true;
                ViewBag.Email = email;
                ViewBag.Role = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
        }

        [HttpPost]
        public async Task<IActionResult> LoginWithBackupCode(string email, string backupCode, string role)
        {
            try
            {
                var res = await _iam.LoginWithBackupCodeAsync(new { Email = email, BackupCode = backupCode, Role = role });

                if (res.Success && res.Data != null) return CompleteLogin(res.Data, role);

                ViewBag.Error = res.Error;
                ViewBag.RequiresBackup = true;
                ViewBag.Email = email;
                ViewBag.Role = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Backup code failed: " + ex.Message;
                ViewBag.RequiresBackup = true;
                ViewBag.Email = email;
                ViewBag.Role = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
        }
        /// <summary>
        /// Show backup code login form - Pure MVC
        /// </summary>
        public IActionResult ShowBackupLogin(string role, string email)
        {
            // ✅ Check if email is provided and not empty
            if (string.IsNullOrEmpty(email?.Trim()))
            {
                // Return to login form with error message
                ViewBag.SelectedRole = role;
                ViewBag.ShowLogin = true;
                ViewBag.ShowRoleSelection = false;
                ViewBag.Error = "Please fill email address before using backup code login.";
                return View(MainView);
            }

            // Email is provided, show backup form
            ViewBag.SelectedRole = role;
            ViewBag.RequiresBackup = true;
            ViewBag.ShowLogin = true;
            ViewBag.Role = role;
            ViewBag.Email = email;
            ViewBag.ShowRoleSelection = false;
            return View(MainView);
        }


        /* ═══════ TOTP LOGIN FLOW ═══════ */
        [HttpPost]
        public async Task<IActionResult> LoginWithTotp(string email, string totpCode, string role)
        {
            try
            {
                var cleanTotpCode = totpCode?.Replace(" ", "").Trim();

                if (string.IsNullOrEmpty(cleanTotpCode) || cleanTotpCode.Length != 6)
                {
                    ViewBag.Error = "Please enter a valid 6-digit TOTP code.";
                    ViewBag.SelectedRole = role;
                    ViewBag.ShowLogin = true;
                    return View(MainView);
                }

                var res = await _iam.VerifyTotpAsync(new
                {
                    Email = email,
                    TotpCode = cleanTotpCode,
                    Role = role,
                    DeviceFingerprint = GetDeviceFingerprint()
                });

                if (res.Success && res.Data != null) return CompleteLogin(res.Data, role);

                ViewBag.Error = res.Error;
                ViewBag.SelectedRole = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "TOTP verification failed: " + ex.Message;
                ViewBag.SelectedRole = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
        }

        /* ═══════ TOTP SETUP FLOW ═══════ */
        [HttpPost]
        public async Task<IActionResult> SetupTotp()
        {
            try
            {
                var email = SGet("NewUserEmail");
                if (string.IsNullOrEmpty(email))
                {
                    ViewBag.Error = "Unable to setup TOTP. Please complete registration first.";
                    ViewBag.ShowRoleSelection = true;
                    return View(MainView);
                }

                var res = await _iam.SetupTotpAsync(new { Email = email });

                if (res.Success && res.Data != null)
                {
                    ViewBag.ShowTotpSetup = true;
                    ViewBag.Email = email;
                    ViewBag.Role = SGet("NewUserRole");
                    ViewBag.QrCodeUri = res.Data.QrCodeUri;
                    ViewBag.ManualEntryCode = res.Data.ManualEntryCode;
                    ViewBag.SecretKey = res.Data.SecretKey;
                    ViewBag.Success = "Scan the QR code with your authenticator app";
                    return View(MainView);
                }

                ViewBag.Error = res.Error;
                ViewBag.ShowBackupCodes = true;
                ViewBag.Email = email;
                ViewBag.Role = SGet("NewUserRole");
                return View(MainView);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Failed to setup TOTP: " + ex.Message;
                ViewBag.ShowBackupCodes = true;
                ViewBag.Email = SGet("NewUserEmail");
                ViewBag.Role = SGet("NewUserRole");
                return View(MainView);
            }
        }

        [HttpPost]
        public async Task<IActionResult> EnableTotp(string totpCode)
        {
            try
            {
                var cleanTotpCode = totpCode?.Replace(" ", "").Trim();

                if (string.IsNullOrEmpty(cleanTotpCode) || cleanTotpCode.Length != 6)
                {
                    ViewBag.Error = "Please enter a valid 6-digit code from your authenticator app.";
                    ViewBag.ShowTotpSetup = true;
                    ViewBag.Email = SGet("NewUserEmail");
                    ViewBag.Role = SGet("NewUserRole");
                    return View(MainView);
                }

                var res = await _iam.EnableTotpAsync(new { TotpCode = cleanTotpCode });

                if (res.Success)
                {
                    ViewBag.Success = "TOTP enabled successfully! You can now use your authenticator app to login.";
                    return CompleteRegistrationFlow();
                }

                ViewBag.Error = res.Error;
                ViewBag.ShowTotpSetup = true;
                ViewBag.Email = SGet("NewUserEmail");
                ViewBag.Role = SGet("NewUserRole");
                return View(MainView);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Failed to enable TOTP: " + ex.Message;
                ViewBag.ShowTotpSetup = true;
                ViewBag.Email = SGet("NewUserEmail");
                ViewBag.Role = SGet("NewUserRole");
                return View(MainView);
            }
        }

        [HttpPost]
        public async Task<IActionResult> TrustDevice(string email, string role)
        {
            try
            {
                await _iam.RegisterDeviceAsync(new { Email = email, DeviceFingerprint = GetDeviceFingerprint() });

                ViewBag.Success = "Device registered as trusted";
                ViewBag.RequiresOtp = true;
                ViewBag.Email = email;
                ViewBag.Role = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Failed to trust device: " + ex.Message;
                ViewBag.RequiresOtp = true;
                ViewBag.Email = email;
                ViewBag.Role = role;
                ViewBag.ShowLogin = true;
                return View(MainView);
            }
        }

        /* ═══════ REGISTRATION FLOW ═══════ */
        [HttpPost]
        public async Task<IActionResult> ProcessRegister(string fullName, string email, string phone,
                                                         string password, string confirmPassword,
                                                         string role, bool trustDevice = false)
        {
            try
            {
                if (password != confirmPassword)
                {
                    ViewBag.Error = "Passwords do not match!";
                    ViewBag.SelectedRole = role;
                    ViewBag.ShowRegister = true;
                    return View(MainView);
                }

                var breach = await _iam.CheckPasswordBreachAsync(new { Password = password });
                if (breach.Success && breach.Data?.IsBreached == true)
                {
                    ViewBag.Error = "This password has appeared in data breaches. Choose another.";
                    ViewBag.SelectedRole = role;
                    ViewBag.ShowRegister = true;
                    return View(MainView);
                }

                var regRes = await _iam.RegisterAsync(new
                {
                    FullName = fullName,
                    Email = email,
                    Phone = phone,
                    Password = password,
                    Role = role
                });

                if (!regRes.Success || regRes.Data == null)
                {
                    ViewBag.Error = regRes.Error;
                    ViewBag.SelectedRole = role;
                    ViewBag.ShowRegister = true;
                    return View(MainView);
                }

                if (trustDevice)
                {
                    await _iam.RegisterDeviceAsync(new { Email = email, DeviceFingerprint = GetDeviceFingerprint() });
                }

                SSet("NewUserToken", regRes.Data.Token);
                SSet("NewUserId", regRes.Data.UserId.ToString());
                SSet("NewUserEmail", regRes.Data.Email);
                SSet("NewUserRole", regRes.Data.Role);

                ViewBag.ShowSecuritySetup = true;
                ViewBag.Email = regRes.Data.Email;
                ViewBag.Role = regRes.Data.Role;
                ViewBag.Success = "Registration successful! Please set up security.";
                return View(MainView);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Registration failed: " + ex.Message;
                ViewBag.SelectedRole = role;
                ViewBag.ShowRegister = true;
                return View(MainView);
            }
        }

        [HttpPost]
        public async Task<IActionResult> SetupSecurityQuestion(string question, string answer)
        {
            try
            {
                var res = await _iam.SetSecurityQuestionAsync(new { Question = question, Answer = answer });

                if (res.Success)
                {
                    var backup = await _iam.GenerateBackupCodesAsync();

                    if (backup.Success && backup.Data != null)
                    {
                        ViewBag.ShowBackupCodes = true;
                        ViewBag.BackupCodes = backup.Data.BackupCodes;
                        ViewBag.Email = SGet("NewUserEmail");
                        ViewBag.Role = SGet("NewUserRole");
                        ViewBag.Success = "Security question saved! Here are your backup codes.";
                        return View(MainView);
                    }

                    return CompleteRegistrationFlow();
                }

                ViewBag.Error = res.Error;
                ViewBag.ShowSecuritySetup = true;
                ViewBag.Email = SGet("NewUserEmail");
                ViewBag.Role = SGet("NewUserRole");
                return View(MainView);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Failed to save security question: " + ex.Message;
                ViewBag.ShowSecuritySetup = true;
                ViewBag.Email = SGet("NewUserEmail");
                ViewBag.Role = SGet("NewUserRole");
                return View(MainView);
            }
        }

        [HttpPost]
        public IActionResult CompleteRegistration() => CompleteRegistrationFlow();

        /* ═══════ LOGOUT ═══════ */
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            try { await _iam.LogoutAsync(); }
            catch { /* ignore */ }

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        /* ═══════ HELPERS ═══════ */
        private IActionResult CompleteLogin(dynamic tokenData, string role)
        {
            SSet("JwtToken", tokenData.Token?.ToString() ?? "");
            SSet("UserRole", tokenData.Role?.ToString() ?? role);
            SSet("UserId", tokenData.UserId?.ToString() ?? "0");
            SSet("UserName", tokenData.Email?.ToString() ?? tokenData.FullName?.ToString() ?? "");

            ClearPendingData();
            return RedirectToDashboard(role);
        }

        private IActionResult CompleteRegistrationFlow()
        {
            var token = SGet("NewUserToken") ?? "";
            var role = SGet("NewUserRole") ?? "";
            var email = SGet("NewUserEmail") ?? "";
            var userId = SGet("NewUserId") ?? "0";

            SSet("JwtToken", token);
            SSet("UserRole", role);
            SSet("UserId", userId);
            SSet("UserName", email);

            ClearNewUserData();
            return RedirectToDashboard(role);
        }

        private IActionResult RedirectToDashboard(string role) =>
            role.ToLower() switch
            {
                "consumer" => RedirectToAction("UserDashboard", "Dashboard"),
                "worker" => RedirectToAction("WorkerDashboard", "Dashboard"),
                "admin" => RedirectToAction("AdminDashboard", "Dashboard"),
                _ => RedirectToAction("UserDashboard", "Dashboard")
            };

        private void ClearPendingData()
        {
            HttpContext.Session.Remove("PendingLoginEmail");
            HttpContext.Session.Remove("PendingLoginRole");
            HttpContext.Session.Remove("PendingLoginToken");
            ClearNewUserData();
        }

        private void ClearNewUserData()
        {
            HttpContext.Session.Remove("NewUserToken");
            HttpContext.Session.Remove("NewUserId");
            HttpContext.Session.Remove("NewUserEmail");
            HttpContext.Session.Remove("NewUserRole");
        }
    }
}
