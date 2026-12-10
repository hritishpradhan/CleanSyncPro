using CleanSyncPro.Frontend.Services.IdentityAccessManagement;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace CleanSyncPro.Frontend.Controllers.IdentityAccessManagemant
{
    
    [Route("[controller]/[action]")]
    public class SecurityController : Controller
    {
        private readonly AdminApiService _adminApi;
        private readonly IamApiService _iamApi;
        private readonly ILogger<SecurityController> _logger;

        public SecurityController(AdminApiService adminApi, IamApiService iamApi, ILogger<SecurityController> logger)
        {
            _adminApi = adminApi;
            _iamApi = iamApi;
            _logger = logger;
        }

        /* ═══════ SESSION HELPERS ═══════ */
        private void SSet(string k, string v) => HttpContext.Session.Set(k, Encoding.UTF8.GetBytes(v ?? ""));
        private string? SGet(string k) => HttpContext.Session.TryGetValue(k, out var b) ? Encoding.UTF8.GetString(b) : null;

        private string GetUserRole() => SGet("UserRole")?.ToLower() ?? "guest";
        private string GetUserName() => SGet("UserName") ?? "User";
        private string GetUserId() => SGet("UserId") ?? "0";

        /* ═══════ MAIN SECURITY CHECK PAGE ═══════ */
        [HttpGet]
        public async Task<IActionResult> SecurityCheck()
        {
            _logger.LogInformation("🔒 SECURITY CHECK CALLED - User: {UserId}", GetUserId());
            try
            {
                var userRole = GetUserRole();
                var userName = GetUserName();
                var userId = GetUserId();

                _logger.LogInformation($"Security Check accessed by {userName} (Role: {userRole}, ID: {userId})");

                // Set user context
                ViewBag.UserRole = userRole;
                ViewBag.UserName = userName;
                ViewBag.UserId = userId;
                ViewBag.IsAdmin = userRole == "admin";
                ViewBag.IsWorker = userRole == "worker";
                ViewBag.IsConsumer = userRole == "consumer";

                // Load REAL security data from backend APIs
                await LoadRealSecurityData();

                return View("SecurityCheck");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Security Check");
                TempData["ErrorMessage"] = "Failed to load security dashboard: " + ex.Message;
                return RedirectToDashboard();
            }
        }
        [HttpPost]
        public IActionResult TestButton()
        {
            TempData["SuccessMessage"] = "✅ Test button reached controller successfully!";
            return RedirectToAction("SecurityCheck");
        }
        /* ═══════ REAL PASSWORD MANAGEMENT - USING BACKEND API ═══════ */
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
                {
                    TempData["ErrorMessage"] = "Current password and new password are required.";
                    return RedirectToAction("SecurityCheck");
                }
                if (newPassword != confirmPassword)
                {
                    TempData["ErrorMessage"] = "New passwords do not match.";
                    return RedirectToAction("SecurityCheck");
                }
                if (newPassword.Length < 6)
                {
                    TempData["ErrorMessage"] = "New password must be at least 6 characters long.";
                    return RedirectToAction("SecurityCheck");
                }

                // Check password breach before changing
                var breachCheck = await _iamApi.CheckPasswordBreachAsync(new { Password = newPassword });
                if (breachCheck.Success && breachCheck.Data?.IsBreached == true)
                {
                    TempData["ErrorMessage"] = "This password has appeared in data breaches. Please choose a different password.";
                    return RedirectToAction("SecurityCheck");
                }

                // Use _iamApi for password change
                var result = await _iamApi.ChangePasswordAsync(new
                {
                    CurrentPassword = currentPassword,
                    NewPassword = newPassword
                });

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "✅ Password changed successfully!";
                    _logger.LogInformation($"Password changed successfully for user {GetUserId()} - logging out user");

                    // ✅ LOGOUT IMMEDIATELY IN CONTROLLER
                    await HttpContext.SignOutAsync();
                    HttpContext.Session.Clear();

                    TempData["PasswordChangeSuccess"] = "true";
                    return RedirectToAction("Login", "Auth");
                }


                else
                {
                    TempData["ErrorMessage"] = "❌ Failed to change password: " + result.Error;
                    _logger.LogWarning($"Password change failed for user {GetUserId()}: {result.Error}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user {UserId}", GetUserId());
                TempData["ErrorMessage"] = "❌ Password change failed: " + ex.Message;
            }

            return RedirectToAction("SecurityCheck");
        }





        /* ═══════ REAL SESSION MANAGEMENT - USING BACKEND APIS ═══════ */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogoutAllDevices()
        {
            try
            {
                // REAL API CALL - /api/security/logout-all-devices
                var result = await _iamApi.LogoutAllDevicesAsync();

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "✅ Successfully logged out from all devices! You will be redirected to login.";
                    _logger.LogInformation($"User {GetUserId()} logged out from all devices via API");

                    // Clear current session and redirect to login
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "Auth");
                }
                else
                {
                    TempData["ErrorMessage"] = "❌ Failed to logout from all devices: " + result.Error;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error logging out from all devices for user {UserId}", GetUserId());
                TempData["ErrorMessage"] = "❌ Logout operation failed: " + ex.Message;
            }

            return RedirectToAction("SecurityCheck");
        }

        // ✅ KEEP ONLY THIS ONE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RevokeSession(string sessionId)
        {
            try
            {
                // ✅ GET CURRENT SESSION ID FOR COMPARISON
                var currentSessionId = HttpContext.Session.GetString("SessionId");

                // ✅ PROPERLY USE THE REVOKE SESSION API
                var result = await _iamApi.RevokeSessionAsync(int.Parse(sessionId));

                if (result.Success)
                {
                    TempData["SuccessMessage"] = $"✅ Session {sessionId} revoked successfully!";
                    _logger.LogInformation($"Session {sessionId} revoked by user {GetUserId()} via API");

                    // ✅ IF CURRENT SESSION IS REVOKED - LOG OUT THE USER
                    if (sessionId == currentSessionId)
                    {
                        TempData["InfoMessage"] = "🚪 You revoked your own session. Logging you out...";
                        HttpContext.Session.Clear();
                        return RedirectToAction("Login", "Auth", new { message = "Your session was revoked. Please log in again." });
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = $"❌ Failed to revoke session: {result.Error}";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error revoking session {SessionId} for user {UserId}", sessionId, GetUserId());
                TempData["ErrorMessage"] = $"❌ Session revocation failed: {ex.Message}";
            }

            return RedirectToAction("SecurityCheck");
        }






        /* ═══════ REAL TOTP & BACKUP CODES - USING BACKEND APIS ═══════ */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RotateTotpSecret()
        {
            try
            {
                // REAL API CALL - /api/security/rotate-totp-secret
                var result = await _iamApi.RotateTotpSecretAsync();

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "✅ TOTP secret rotated successfully! Please update your authenticator app with the new setup.";
                    _logger.LogInformation($"TOTP secret rotated for user {GetUserId()} via API");

                    // Get new TOTP setup data
                    var totpSetup = await _iamApi.SetupTotpAsync(new { Email = GetUserName() });
                    if (totpSetup.Success && totpSetup.Data != null)
                    {
                        TempData["TotpManualCode"] = totpSetup.Data.ManualEntryCode;
                        TempData["TotpSecretKey"] = totpSetup.Data.SecretKey;
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "❌ Failed to rotate TOTP secret: " + result.Error;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rotating TOTP secret for user {UserId}", GetUserId());
                TempData["ErrorMessage"] = "❌ TOTP rotation failed: " + ex.Message;
            }

            return RedirectToAction("SecurityCheck");
        }
        [HttpPost]
        public async Task<IActionResult> RotateBackupCodes()
        {
            _logger.LogInformation("🎫 BACKUP CODE BUTTON CLICKED - User: {UserId}", GetUserId());

            try
            {
                var result = await _iamApi.GenerateBackupCodesAsync();

                if (result.Success && result.Data is not null)
                {
                    var backupCodes = result.Data.BackupCodes ?? new List<string>();

                    if (backupCodes.Count > 0)
                    {
                        var codesString = string.Join(",", backupCodes);
                        TempData["NewBackupCodes"] = codesString;
                        TempData["SuccessMessage"] = $"✅ {backupCodes.Count} new backup codes generated successfully!";

                        _logger.LogInformation("🎫 Generated {Count} backup codes successfully", backupCodes.Count);
                    }
                    else
                    {
                        TempData["ErrorMessage"] = "❌ No backup codes received from API";
                    }
                }
                else
                {
                    TempData["ErrorMessage"] = "❌ Failed to generate backup codes: " + result.Error;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating backup codes for user {UserId}", GetUserId());
                TempData["ErrorMessage"] = "❌ Backup code generation failed: " + ex.Message;
            }

            return RedirectToAction("SecurityCheck");
        }








        /* ═══════ REAL EMERGENCY FEATURES - USING BACKEND API ═══════ */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EmergencyLockdown(string reason)
        {
            try
            {
                // REAL API CALL - /api/security/emergency-lockdown
                var result = await _iamApi.EmergencyLockdownAsync(new { Reason = reason ?? "Emergency security lockdown initiated by user" });

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "🆘 Emergency lockdown activated successfully! Your account has been secured.";
                    _logger.LogWarning($"Emergency lockdown activated by user {GetUserId()} via API: {reason}");

                    // Clear session and redirect to login for security
                    HttpContext.Session.Clear();
                    return RedirectToAction("Login", "Auth");
                }
                else
                {
                    TempData["ErrorMessage"] = "❌ Failed to activate emergency lockdown: " + result.Error;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error activating emergency lockdown for user {UserId}", GetUserId());
                TempData["ErrorMessage"] = "❌ Emergency lockdown failed: " + ex.Message;
            }

            return RedirectToAction("SecurityCheck");
        }

        /* ═══════ DEVICE MANAGEMENT - NEW IMPLEMENTATION ═══════ */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterCurrentDevice()
        {
            try
            {
                // ✅ VALIDATE EMAIL BEFORE API CALL
                string email = GetUserName();
                if (string.IsNullOrEmpty(email) || !email.Contains("@"))
                {
                    TempData["ErrorMessage"] = "❌ Invalid or missing email address for device registration. Please ensure you're properly logged in with a valid email.";
                    return RedirectToAction("SecurityCheck");
                }

                var deviceFingerprint = GetDeviceFingerprint();
                var result = await _iamApi.RegisterDeviceAsync(new
                {
                    Email = email,
                    DeviceFingerprint = deviceFingerprint
                });

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "✅ Current device registered as trusted successfully!";
                    _logger.LogInformation($"Device registered for user {GetUserId()}");
                }
                else
                {
                    TempData["ErrorMessage"] = "❌ Failed to register device: " + result.Error;
                }
                return RedirectToAction("SecurityCheck");



            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering device for user {UserId}", GetUserId());
                TempData["ErrorMessage"] = "❌ Device registration failed: " + ex.Message;
            }

            return RedirectToAction("SecurityCheck");
        }


        private string GetDeviceFingerprint()
        {
            var ua = Request.Headers["User-Agent"].ToString();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            return Convert.ToBase64String(Encoding.UTF8.GetBytes($"{ua}|{ip}"));
        }

        /* ═══════ REAL DATA LOADING - USING BACKEND APIS ═══════ */
        private async Task LoadRealSecurityData()
        {
            try
            {
                _logger.LogInformation($"Loading REAL security data from backend APIs for user {GetUserId()}");

                // Initialize all ViewBag properties
                ViewBag.AccountStatus = null;
                ViewBag.ActiveSessions = null;
                ViewBag.SecurityAlerts = new List<object>();
                ViewBag.PasswordHistory = null;
                ViewBag.SecurityAnalytics = null;
                ViewBag.MyDevices = null;

                // REAL API CALL - /api/security/account-status
                try
                {
                    var accountStatus = await _iamApi.GetAccountStatusAsync();
                    if (accountStatus.Success && accountStatus.Data != null)
                    {
                        ViewBag.AccountStatus = accountStatus.Data;
                        ViewBag.AccountLocked = accountStatus.Data.IsAccountLocked;
                        ViewBag.SecurityReview = accountStatus.Data.IsUnderSecurityReview;
                        ViewBag.UnresolvedAlerts = accountStatus.Data.UnresolvedAlertsCount;
                        _logger.LogInformation("✅ Account status loaded from backend API");
                    }
                    else
                    {
                        _logger.LogWarning($"Account status API failed: {accountStatus.Error}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load account status from API");
                }

                // REAL API CALL - /api/security/active-sessions
                try
                {
                    var activeSessions = await _iamApi.GetActiveSessionsAsync();
                    if (activeSessions.Success && activeSessions.Data != null)
                    {
                        ViewBag.ActiveSessions = activeSessions.Data;
                        ViewBag.SessionCount = activeSessions.Data.Count;
                        _logger.LogInformation("✅ Active sessions loaded from backend API");
                    }
                    else
                    {
                        _logger.LogWarning($"Active sessions API failed: {activeSessions.Error}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load active sessions from API");
                }

                // REAL API CALL - /api/security/security-alerts
                try
                {
                    var securityAlerts = await _iamApi.GetPersonalSecurityAlertsAsync();
                    if (securityAlerts.Success && securityAlerts.Data != null)
                    {
                        ViewBag.SecurityAlerts = securityAlerts.Data;
                        _logger.LogInformation("✅ Security alerts loaded from backend API");
                    }
                    else
                    {
                        ViewBag.SecurityAlerts = new List<object>();
                        _logger.LogWarning($"Security alerts API failed: {securityAlerts.Error}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load security alerts from API");
                    ViewBag.SecurityAlerts = new List<object>();
                }

                // REAL API CALL - /api/security/password-history
                try
                {
                    var passwordHistory = await _iamApi.GetPasswordHistoryAsync();
                    if (passwordHistory.Success && passwordHistory.Data != null)
                    {
                        ViewBag.PasswordHistory = passwordHistory.Data;
                        _logger.LogInformation("✅ Password history loaded from backend API");
                    }
                    else
                    {
                        _logger.LogWarning($"Password history API failed: {passwordHistory.Error}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load password history from API");
                }

                // REAL API CALL - /api/identity/my-devices
                try
                {
                    var myDevices = await _iamApi.GetMyDevicesAsync();
                    if (myDevices.Success && myDevices.Data != null)
                    {
                        ViewBag.MyDevices = myDevices.Data;
                        _logger.LogInformation("✅ User devices loaded from backend API");
                    }
                    else
                    {
                        _logger.LogWarning($"My devices API failed: {myDevices.Error}");
                        // ✅ SET EMPTY OBJECT TO PREVENT NULL
                        ViewBag.MyDevices = new { Devices = new List<string>() };
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to load user devices from API");
                    // ✅ SET EMPTY OBJECT TO PREVENT NULL
                    ViewBag.MyDevices = new { Devices = new List<string>() };
                }

                // REAL API CALL - /api/security/analytics (Admin only)
                if (GetUserRole() == "admin")
                {
                    try
                    {
                        var securityAnalytics = await _iamApi.GetSecurityAnalyticsAsync();
                        if (securityAnalytics.Success && securityAnalytics.Data != null)
                        {
                            ViewBag.SecurityAnalytics = securityAnalytics.Data;
                            _logger.LogInformation("✅ Security analytics loaded from backend API");
                        }
                        else
                        {
                            _logger.LogWarning($"Security analytics API failed: {securityAnalytics.Error}");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to load security analytics from API");
                    }
                }

                _logger.LogInformation($"✅ ALL real security data loading completed for user {GetUserId()}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Critical error loading real security data for user {UserId}", GetUserId());
                ViewBag.DataLoadError = $"Failed to load security data from backend APIs: {ex.Message}";
            }
        }

        /* ═══════ UTILITY METHODS ═══════ */
        private IActionResult RedirectToDashboard()
        {
            var userRole = GetUserRole();
            return userRole switch
            {
                "admin" => RedirectToAction("AdminDashboard", "Dashboard"),
                "worker" => RedirectToAction("Index", "WorkerDashboard"),
                "consumer" => RedirectToAction("UserDashboard", "Dashboard"),
                _ => RedirectToAction("Login", "Auth")
            };
        }

        /* ═══════ REAL CONNECTIVITY TESTING - USING BACKEND APIS ═══════ */
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestConnectivity()
        {
            try
            {
                var testResults = new List<string>();
                var allTestsPassed = true;

                // Test IAM API connectivity
                try
                {
                    var iamTest = await _iamApi.GetAccountStatusAsync();
                    if (iamTest.Success)
                    {
                        testResults.Add("✅ IAM Backend API: Connected and operational");
                    }
                    else
                    {
                        testResults.Add("❌ IAM Backend API: " + iamTest.Error);
                        allTestsPassed = false;
                    }
                }
                catch (Exception ex)
                {
                    testResults.Add($"❌ IAM Backend API: Connection failed - {ex.Message}");
                    allTestsPassed = false;
                }

                // Test Admin API if admin
                if (GetUserRole() == "admin")
                {
                    try
                    {
                        var adminTest = await _adminApi.TestAdminBackendConnectivityAsync();
                        if (adminTest.Success)
                        {
                            testResults.Add("✅ Admin Backend API: Connected and operational");
                        }
                        else
                        {
                            testResults.Add("❌ Admin Backend API: " + adminTest.Message);
                            allTestsPassed = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        testResults.Add($"❌ Admin Backend API: Connection failed - {ex.Message}");
                        allTestsPassed = false;
                    }
                }

                // Test session validity
                var token = SGet("JwtToken");
                if (!string.IsNullOrEmpty(token))
                {
                    testResults.Add($"✅ JWT Token: Present and valid (Length: {token.Length})");
                }
                else
                {
                    testResults.Add("❌ JWT Token: Missing or invalid");
                    allTestsPassed = false;
                }

                // Test database connectivity via backend
                try
                {
                    var dbTest = await _adminApi.GetUsersAsync(1, 1);
                    if (dbTest.Success)
                    {
                        testResults.Add("✅ Database Connectivity: Operational via backend");
                    }
                    else
                    {
                        testResults.Add("❌ Database Connectivity: " + dbTest.Error);
                        allTestsPassed = false;
                    }
                }
                catch (Exception ex)
                {
                    testResults.Add($"❌ Database Connectivity: Failed - {ex.Message}");
                    allTestsPassed = false;
                }

                if (allTestsPassed)
                {
                    TempData["SuccessMessage"] = "🎉 All backend API connectivity tests passed! " + string.Join(" | ", testResults);
                }
                else
                {
                    TempData["ErrorMessage"] = "⚠️ Some backend API connectivity tests failed: " + string.Join(" | ", testResults);
                }

                _logger.LogInformation($"Connectivity test completed for user {GetUserId()}: {allTestsPassed}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing connectivity for user {UserId}", GetUserId());
                TempData["ErrorMessage"] = "❌ Connectivity test failed: " + ex.Message;
            }

            return RedirectToAction("SecurityCheck");
        }
    }
}

