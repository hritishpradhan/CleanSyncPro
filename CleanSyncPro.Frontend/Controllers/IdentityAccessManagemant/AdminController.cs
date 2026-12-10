using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using CleanSyncPro.Frontend.Models.IdentityAccessManagement;
using CleanSyncPro.Frontend.Services.IdentityAccessManagement;

namespace CleanSyncPro.Frontend.Controllers.IdentityAccessManagemant
{
    /// <summary>
    /// Admin Controller providing real backend data for admin dashboard operations.
    /// Integrates with AdminDashboard views using AdminApiService.
    /// Pure MVC implementation with no JavaScript dependencies.
    /// </summary>
    
     
    [Route("[controller]/[action]")]
    public class AdminController : Controller
    {
        private readonly AdminApiService _adminApi;
        private readonly ILogger<AdminController> _logger;

        public AdminController(AdminApiService adminApi, ILogger<AdminController> logger)
        {
            _adminApi = adminApi;
            _logger = logger;
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TestButton()
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            TempData["SuccessMessage"] = "✅ SUCCESS! Admin authentication is working perfectly!";
            return RedirectToAction("Dashboard");
        }
        /* ═══════════════════════════════════════════════════════════════
    AUTHENTICATION & AUTHORIZATION HELPERS - ENHANCED
    ═══════════════════════════════════════════════════════════════ */

        private string? GetSessionValueSafe(string key)
        {
            try
            {
                if (HttpContext?.Session == null)
                {
                    _logger.LogError($"HttpContext.Session is null when reading key: {key}");
                    return null;
                }

                // Force session to load
                _ = HttpContext.Session.IsAvailable;

                var sessionId = HttpContext.Session.Id;
                _logger.LogDebug($"Reading session - ID: {sessionId}, Key: {key}");

                if (HttpContext.Session.TryGetValue(key, out var bytes))
                {
                    var value = System.Text.Encoding.UTF8.GetString(bytes);
                    var hasValue = !string.IsNullOrEmpty(value);
                    _logger.LogDebug($"Session key '{key}' - Found: {hasValue}, Length: {(hasValue ? value.Length : 0)}");
                    return value;
                }

                _logger.LogDebug($"Session key '{key}' not found in session {sessionId}");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Exception reading session value for key: {key}");
                return null;
            }
        }

        /// <summary>
        /// Check if current admin can impersonate the target user
        /// </summary>
        private async Task<bool> CanImpersonateUser(int targetUserId)
        {
            try
            {
                // Get target user details first
                var userResult = await _adminApi.GetUserDetailsAsync(targetUserId);
                if (!userResult.Success || userResult.Data == null)
                {
                    return false;
                }

                var targetUser = userResult.Data;

                // Prevent impersonating other admins (security rule)
                if (targetUser.Roles.Any(r => r.RoleName.Equals("admin", StringComparison.OrdinalIgnoreCase)))
                {
                    return false;
                }

                // Prevent impersonating locked accounts
                if (targetUser.IsAccountLocked)
                {
                    return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private string? SGet(string k) => GetSessionValueSafe(k);

        private bool IsAuthenticated()
        {
            var token = SGet("JwtToken");
            return !string.IsNullOrEmpty(token);
        }

        private bool IsAdmin()
        {
            var userRole = SGet("UserRole");
            return userRole?.ToLower() == "admin";
        }

        private void SetUserContext()
        {
            ViewBag.UserName = SGet("UserName") ?? "Admin";
            ViewBag.UserId = SGet("UserId") ?? "0";
            ViewBag.UserRole = SGet("UserRole") ?? "admin";
        }

        private IActionResult CheckAdminAccess()
        {
            try
            {
                // Enhanced session availability check
                if (HttpContext?.Session?.IsAvailable != true)
                {
                    _logger.LogError("Session is not available");
                    return RedirectToAction("Login", "Auth");
                }

                var sessionId = HttpContext.Session.Id;
                var token = SGet("JwtToken");
                var userRole = SGet("UserRole");
                var userId = SGet("UserId");

                _logger.LogInformation($"Admin Access Check - SessionId: {sessionId}, Token: {(string.IsNullOrEmpty(token) ? "NULL" : "EXISTS")}, Role: {userRole}, UserId: {userId}");

                // Critical: Check if user is authenticated at all
                if (string.IsNullOrEmpty(token))
                {
                    _logger.LogWarning("No JWT token found in session - redirecting to login");
                    return RedirectToAction("Login", "Auth");
                }

                // Enhanced role validation with multiple formats
                if (string.IsNullOrEmpty(userRole))
                {
                    _logger.LogWarning("No user role found in session - redirecting to login");
                    return RedirectToAction("Login", "Auth");
                }

                // Case-insensitive role check with multiple possible values
                var normalizedRole = userRole.ToLower().Trim();
                if (normalizedRole != "admin" && normalizedRole != "Admin" && normalizedRole != "ADMIN")
                {
                    _logger.LogWarning($"Invalid role for admin access: '{userRole}' (normalized: '{normalizedRole}') - redirecting to login");
                    return RedirectToAction("Login", "Auth");
                }

                _logger.LogInformation($"✅ Admin access granted - User: {userId}, Role: {userRole}, Session: {sessionId}");
                SetUserContext();
                return null!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Session access error during admin check - redirecting to login");
                return RedirectToAction("Login", "Auth");
            }
        }




        /* ═══════════════════════════════════════════════════════════════
           MAIN DASHBOARD VIEW
           ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Main dashboard view with all admin data - Pure MVC implementation
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                // Fetch all dashboard data in parallel for better performance
                var dashboardStatsTask = GetDashboardStatsData();
                var usersTask = _adminApi.GetUsersAsync(1, 50);
                var rolesTask = _adminApi.GetRoleHierarchyAsync();
                var alertsTask = _adminApi.GetAdminSecurityAlertsAsync();

                await Task.WhenAll(dashboardStatsTask, usersTask, rolesTask, alertsTask);

                // Pass real backend data to view via ViewBag
                ViewBag.DashboardStats = await dashboardStatsTask;
                ViewBag.Users = (await usersTask).Success ? (await usersTask).Data?.Data ?? new List<UserDirectoryItem>() : new List<UserDirectoryItem>();
                ViewBag.Roles = (await rolesTask).Success ? (await rolesTask).Data?.Roles ?? new List<RoleItem>() : new List<RoleItem>();
                ViewBag.SecurityAlerts = (await alertsTask).Success ? (await alertsTask).Data?.Alerts ?? new List<SecurityAlert>() : new List<SecurityAlert>();

                // Show success message if any operation was completed
                if (TempData["SuccessMessage"] != null)
                {
                    ViewBag.SuccessMessage = TempData["SuccessMessage"];
                }

                if (TempData["ErrorMessage"] != null)
                {
                    ViewBag.ErrorMessage = TempData["ErrorMessage"];
                }

                // Add back navigation
                ViewBag.BackToDashboard = "/Dashboard/AdminDashboard";

                return View("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load admin dashboard");
                ViewBag.ErrorMessage = "Failed to load dashboard data: " + ex.Message;
                return View("Dashboard");
            }
        }

        private async Task<dynamic> GetDashboardStatsData()
        {
            try
            {
                var usersResult = await _adminApi.GetUsersAsync(1, 1000);
                var alertsResult = await _adminApi.GetAdminSecurityAlertsAsync();

                return new
                {
                    TotalUsers = usersResult.Success ? usersResult.Data?.TotalCount ?? 0 : 0,
                    ActiveUsers = usersResult.Success ? usersResult.Data?.Data.Count(u => u.IsActive) ?? 0 : 0,
                    LockedUsers = usersResult.Success ? usersResult.Data?.Data.Count(u => u.IsAccountLocked) ?? 0 : 0,
                    SecurityAlerts = alertsResult.Success ? alertsResult.Data?.Count ?? 0 : 0
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get dashboard statistics");
                return new { TotalUsers = 0, ActiveUsers = 0, LockedUsers = 0, SecurityAlerts = 0 };
            }
        }

        /* ═══════════════════════════════════════════════════════════════
           USER ACCOUNT CONTROL ACTIONS
           ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Lock user account
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LockUser(int userId, string reason = "Admin action", int durationMinutes = 60)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var request = new LockAccountRequest
                {
                    Reason = reason,
                    DurationMinutes = durationMinutes
                };

                var result = await _adminApi.LockUserAccountAsync(userId, request);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = $"User account locked successfully for {durationMinutes} minutes.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} locked user {userId} for reason: {reason}");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to lock user account: " + result.Error;
                    _logger.LogError("Failed to lock user {UserId}: {Error}", userId, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while locking user {UserId}", userId);
                TempData["ErrorMessage"] = "Failed to lock user account: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }

        /// <summary>
        /// Unlock user account
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UnlockUser(int userId, string reason = "Admin unlock")
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var request = new UnlockAccountRequest
                {
                    Reason = reason
                };

                var result = await _adminApi.UnlockUserAccountAsync(userId, request);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "User account unlocked successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} unlocked user {userId} for reason: {reason}");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to unlock user account: " + result.Error;
                    _logger.LogError("Failed to unlock user {UserId}: {Error}", userId, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while unlocking user {UserId}", userId);
                TempData["ErrorMessage"] = "Failed to unlock user account: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }

        /// <summary>
        /// Force user logout
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForceLogout(int userId, string reason = "Admin force logout")
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var request = new ForceLogoutRequest
                {
                    Reason = reason
                };

                var result = await _adminApi.ForceUserLogoutAsync(userId, request);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "User logged out successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} forced logout of user {userId} for reason: {reason}");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to logout user: " + result.Error;
                    _logger.LogError("Failed to force logout user {UserId}: {Error}", userId, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while forcing logout of user {UserId}", userId);
                TempData["ErrorMessage"] = "Failed to logout user: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }

        /* ═══════════════════════════════════════════════════════════════
           ROLE MANAGEMENT ACTIONS
           ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Create role from individual form fields - FIXED VERSION
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(string RoleName, string Description, int Level, int? ParentRoleId = null)
        {
            // ✅ ADD THIS DEBUG LOG
            _logger.LogInformation("🔍 CreateRole called with RoleName: {RoleName}, Description: {Description}, Level: {Level}", RoleName, Description, Level);

            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            // Manual validation since we're not using model binding
            if (string.IsNullOrWhiteSpace(RoleName))
            {
                TempData["ErrorMessage"] = "Role name is required.";
                return RedirectToAction("Dashboard");
            }

            if (string.IsNullOrWhiteSpace(Description))
            {
                TempData["ErrorMessage"] = "Role description is required.";
                return RedirectToAction("Dashboard");
            }

            if (Level < 1 || Level > 10)
            {
                TempData["ErrorMessage"] = "Role level must be between 1 and 10.";
                return RedirectToAction("Dashboard");
            }

            // Create request object
            var request = new CreateRoleRequest
            {
                RoleName = RoleName.Trim(),
                Description = Description.Trim(),
                Level = Level,
                ParentRoleId = ParentRoleId
            };

            try
            {
                var result = await _adminApi.CreateRoleAsync(request);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = $"Role '{request.RoleName}' created successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} created role: {request.RoleName}");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to create role: " + result.Error;
                    _logger.LogError("Failed to create role {RoleName}: {Error}", request.RoleName, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while creating role");
                TempData["ErrorMessage"] = "Failed to create role: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }


        /* ═══════════════════════════════════════════════════════════════
           SECURITY MONITORING ACTIONS
           ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Resolve security alert
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolveAlert(int alertId)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.ResolveSecurityAlertAsync(alertId);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Security alert resolved successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} resolved security alert {alertId}");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to resolve alert: " + result.Error;
                    _logger.LogError("Failed to resolve security alert {AlertId}: {Error}", alertId, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while resolving security alert {AlertId}", alertId);
                TempData["ErrorMessage"] = "Failed to resolve alert: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }

        /* ═══════════════════════════════════════════════════════════════
           SYSTEM MAINTENANCE ACTIONS
           ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Cleanup expired sessions
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CleanupSessions()
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.CleanupExpiredSessionsAsync();

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Expired sessions cleaned up successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} cleaned up expired sessions");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to cleanup sessions: " + result.Error;
                    _logger.LogError("Failed to cleanup expired sessions: {Error}", result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while cleaning up expired sessions");
                TempData["ErrorMessage"] = "Failed to cleanup sessions: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }

        /// <summary>
        /// Cleanup expired locks
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CleanupLocks()
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.CleanupExpiredLocksAsync();

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Expired locks cleaned up successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} cleaned up expired locks");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to cleanup locks: " + result.Error;
                    _logger.LogError("Failed to cleanup expired locks: {Error}", result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while cleaning up expired locks");
                TempData["ErrorMessage"] = "Failed to cleanup locks: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }

        /* ═══════════════════════════════════════════════════════════════
           UTILITY ACTIONS
           ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Test admin backend connectivity
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> TestBackendConnection()
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.TestAdminBackendConnectivityAsync();

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Backend connection test successful: " + result.Message;
                }
                else
                {
                    TempData["ErrorMessage"] = "Backend connection test failed: " + result.Message;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to test backend connectivity");
                TempData["ErrorMessage"] = "Connection test failed: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }

        /* ═══════════════════════════════════════════════════════════════
   USER DETAIL MANAGEMENT ACTIONS
   ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Get detailed user information
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> UserDetails(int userId)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var userDetailsTask = _adminApi.GetUserDetailsAsync(userId);
                var userPermissionsTask = _adminApi.GetUserPermissionsAsync(userId);
                var userSessionsTask = _adminApi.GetUserSessionsAsync(userId);
                var userAlertsTask = _adminApi.GetUserSecurityAlertsAsync(userId);

                await Task.WhenAll(userDetailsTask, userPermissionsTask, userSessionsTask, userAlertsTask);

                ViewBag.UserDetails = (await userDetailsTask).Success ? (await userDetailsTask).Data : null;
                ViewBag.UserPermissions = (await userPermissionsTask).Success ? (await userPermissionsTask).Data : null;
                ViewBag.UserSessions = (await userSessionsTask).Success ? (await userSessionsTask).Data : null;
                ViewBag.UserAlerts = (await userAlertsTask).Success ? (await userAlertsTask).Data : null;

                return View("UserDetails");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load user details for user {UserId}", userId);
                TempData["ErrorMessage"] = "Failed to load user details: " + ex.Message;
                return RedirectToAction("Dashboard");
            }
        }

        /// <summary>
        /// Search users with filters - Returns to full dashboard with styling
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> SearchUsers(string searchTerm, string roleFilter, string statusFilter, int page = 1, int pageSize = 50)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var searchRequest = new UserSearchRequest
                {
                    FullName = searchTerm ?? "",
                    Email = searchTerm ?? "",
                    Roles = !string.IsNullOrEmpty(roleFilter) ? new List<string> { roleFilter } : new List<string>(),
                    IsActive = statusFilter switch
                    {
                        "active" => true,
                        "inactive" => false,
                        _ => null
                    },
                    IsLocked = statusFilter == "locked" ? true : null,
                    Page = page,
                    PageSize = pageSize
                };

                var result = await _adminApi.SearchUsersAsync(searchRequest);

                if (result.Success && result.Data != null)
                {
                    ViewBag.SearchTerm = searchTerm;
                    ViewBag.RoleFilter = roleFilter;
                    ViewBag.StatusFilter = statusFilter;

                    // Convert search results to UserDirectoryItem for display
                    var users = result.Data.Data.Select(u => new UserDirectoryItem
                    {
                        UserId = u.UserId,
                        FullName = u.FullName,
                        Email = u.Email,
                        IsActive = u.IsActive,
                        IsAccountLocked = u.IsAccountLocked,
                        CreatedAt = u.CreatedAt,
                        LastLoginAt = null,
                        Roles = u.Roles,
                        TenureDays = u.TenureDays,
                        PerformanceScore = u.PerformanceScore,
                        Phone = ""
                    }).ToList();

                    // GET FULL DASHBOARD DATA - THIS WAS MISSING
                    var dashboardStatsTask = GetDashboardStatsData();
                    var rolesTask = _adminApi.GetRoleHierarchyAsync();
                    var alertsTask = _adminApi.GetAdminSecurityAlertsAsync();

                    await Task.WhenAll(dashboardStatsTask, rolesTask, alertsTask);

                    // PASS ALL DATA TO FULL DASHBOARD
                    ViewBag.DashboardStats = await dashboardStatsTask;
                    ViewBag.Users = users;
                    ViewBag.Roles = (await rolesTask).Success ? (await rolesTask).Data?.Roles ?? new List<RoleItem>() : new List<RoleItem>();
                    ViewBag.SecurityAlerts = (await alertsTask).Success ? (await alertsTask).Data?.Alerts ?? new List<SecurityAlert>() : new List<SecurityAlert>();

                    ViewBag.SuccessMessage = $"Found {result.Data.TotalCount} users matching your criteria";

                    // RETURN TO FULL DASHBOARD, NOT PARTIAL VIEW
                    return View("Dashboard");
                }

                TempData["ErrorMessage"] = "Search failed: " + result.Error;
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to search users");
                TempData["ErrorMessage"] = "Search failed: " + ex.Message;
                return RedirectToAction("Dashboard");
            }
        }


        /// <summary>
        /// Manage user roles
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> ManageUserRoles(int userId)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var userDetailsTask = _adminApi.GetUserDetailsAsync(userId);
                var rolesTask = _adminApi.GetRoleHierarchyAsync();

                await Task.WhenAll(userDetailsTask, rolesTask);

                ViewBag.UserDetails = (await userDetailsTask).Success ? (await userDetailsTask).Data : null;
                ViewBag.AllRoles = (await rolesTask).Success ? (await rolesTask).Data?.Roles ?? new List<RoleItem>() : new List<RoleItem>();

                return View("ManageUserRoles");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load role management for user {UserId}", userId);
                TempData["ErrorMessage"] = "Failed to load role management: " + ex.Message;
                return RedirectToAction("Dashboard");
            }
        }
        /// <summary>
        /// Get users in specific role - MISSING METHOD
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetUsersInRole(string roleName)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.GetUsersInRoleAsync(roleName);
                if (result.Success && result.Data != null)
                {
                    ViewBag.UsersInRole = result.Data.Users;
                    ViewBag.RoleName = roleName;
                    ViewBag.UserCount = result.Data.Count;
                    TempData["SuccessMessage"] = $"Found {result.Data.Count} users in role '{roleName}'";
                }
                else
                {
                    TempData["ErrorMessage"] = $"Failed to get users in role '{roleName}': " + result.Error;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get users in role {RoleName}", roleName);
                TempData["ErrorMessage"] = "Failed to get users in role: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }

        /// <summary>
        /// Assign role to user
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRole(int userId, int roleId)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.AssignUserRoleAsync(userId, roleId);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Role assigned successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} assigned role {roleId} to user {userId}");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to assign role: " + result.Error;
                    _logger.LogError("Failed to assign role {RoleId} to user {UserId}: {Error}", roleId, userId, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while assigning role {RoleId} to user {UserId}", roleId, userId);
                TempData["ErrorMessage"] = "Failed to assign role: " + ex.Message;
            }

            return RedirectToAction("ManageUserRoles", new { userId });
        }

        /// <summary>
        /// Remove role from user
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveRole(int userId, int roleId)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.RemoveUserRoleAsync(userId, roleId);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Role removed successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} removed role {roleId} from user {userId}");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to remove role: " + result.Error;
                    _logger.LogError("Failed to remove role {RoleId} from user {UserId}: {Error}", roleId, userId, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while removing role {RoleId} from user {UserId}", roleId, userId);
                TempData["ErrorMessage"] = "Failed to remove role: " + ex.Message;
            }

            return RedirectToAction("ManageUserRoles", new { userId });
        }

        /* ═══════════════════════════════════════════════════════════════
           USER IMPERSONATION ACTIONS
           ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Start impersonating a user - WITH VALIDATION
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImpersonateUser(int targetUserId, string reason = "Admin impersonation")
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                // ✅ PRE-VALIDATE IMPERSONATION PERMISSIONS
                if (!await CanImpersonateUser(targetUserId))
                {
                    TempData["ErrorMessage"] = "❌ Cannot impersonate this user: Either user is an admin, account is locked, or user doesn't exist.";
                    return RedirectToAction("Dashboard");
                }

                var request = new ImpersonateUserRequest
                {
                    TargetUserId = targetUserId,
                    Reason = reason
                };

                var result = await _adminApi.ImpersonateUserAsync(request);
                if (result.Success)
                {
                    TempData["SuccessMessage"] = $"✅ Impersonation attempted for user ID {targetUserId}. Check if you're now seeing their view.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} started impersonating user {targetUserId}");

                    // ✅ ADD THIS DEBUG LINE to see what happens
                    TempData["InfoMessage"] = $"🔍 Original Admin ID: {ViewBag.UserId}, Target User ID: {targetUserId}";

                    return RedirectToAction("Dashboard", "Admin");  // Fixed redirect
                }

                else
                {
                    TempData["ErrorMessage"] = "❌ Backend error: " + result.Error;
                    _logger.LogError("Backend rejected impersonation for user {UserId}: {Error}", targetUserId, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while impersonating user {UserId}", targetUserId);
                TempData["ErrorMessage"] = "❌ Impersonation failed: " + ex.Message;
            }
            return RedirectToAction("Dashboard");
        }


        /// <summary>
        /// End current impersonation session
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EndImpersonation()
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.EndImpersonationAsync();

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Impersonation session ended successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} ended impersonation session");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to end impersonation: " + result.Error;
                    _logger.LogError("Failed to end impersonation: {Error}", result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while ending impersonation");
                TempData["ErrorMessage"] = "Failed to end impersonation: " + ex.Message;
            }

            return RedirectToAction("Dashboard");
        }
        /* ═══════════════════════════════════════════════════════════════
   PURE MVC USER DETAIL ACTIONS - NO JAVASCRIPT
   ═══════════════════════════════════════════════════════════════ */

        /// <summary>
        /// Show user details in dashboard - Pure MVC approach
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShowUserDetails(int userId)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                // Get user details
                var userDetailsTask = _adminApi.GetUserDetailsAsync(userId);
                var userPermissionsTask = _adminApi.GetUserPermissionsAsync(userId);
                var userSessionsTask = _adminApi.GetUserSessionsAsync(userId);
                var userAlertsTask = _adminApi.GetUserSecurityAlertsAsync(userId);

                await Task.WhenAll(userDetailsTask, userPermissionsTask, userSessionsTask, userAlertsTask);

                // Get regular dashboard data
                var dashboardStatsTask = GetDashboardStatsData();
                var usersTask = _adminApi.GetUsersAsync(1, 50);
                var rolesTask = _adminApi.GetRoleHierarchyAsync();
                var alertsTask = _adminApi.GetAdminSecurityAlertsAsync();

                await Task.WhenAll(dashboardStatsTask, usersTask, rolesTask, alertsTask);

                // Pass all data to dashboard
                ViewBag.DashboardStats = await dashboardStatsTask;
                ViewBag.Users = (await usersTask).Success ? (await usersTask).Data?.Data ?? new List<UserDirectoryItem>() : new List<UserDirectoryItem>();
                ViewBag.Roles = (await rolesTask).Success ? (await rolesTask).Data?.Roles ?? new List<RoleItem>() : new List<RoleItem>();
                ViewBag.SecurityAlerts = (await alertsTask).Success ? (await alertsTask).Data?.Alerts ?? new List<SecurityAlert>() : new List<SecurityAlert>();

                // Add user detail data
                ViewBag.SelectedUserDetails = (await userDetailsTask).Success ? (await userDetailsTask).Data : null;
                ViewBag.SelectedUserPermissions = (await userPermissionsTask).Success ? (await userPermissionsTask).Data : null;
                ViewBag.SelectedUserSessions = (await userSessionsTask).Success ? (await userSessionsTask).Data : null;
                ViewBag.SelectedUserAlerts = (await userAlertsTask).Success ? (await userAlertsTask).Data : null;

                if (ViewBag.SelectedUserDetails != null)
                {
                    ViewBag.SuccessMessage = $"Showing details for user: {((UserDetailResponse)ViewBag.SelectedUserDetails).FullName}";
                }
                else
                {
                    ViewBag.ErrorMessage = "User details could not be loaded.";
                }

                return View("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load user details for user {UserId}", userId);
                TempData["ErrorMessage"] = "Failed to load user details: " + ex.Message;
                return RedirectToAction("Dashboard");
            }
        }

        /// <summary>
        /// Show user roles management in dashboard - Pure MVC approach
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShowUserRoles(int userId)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                // Get user and roles data
                var userDetailsTask = _adminApi.GetUserDetailsAsync(userId);
                var allRolesTask = _adminApi.GetRoleHierarchyAsync();

                // Get regular dashboard data
                var dashboardStatsTask = GetDashboardStatsData();
                var usersTask = _adminApi.GetUsersAsync(1, 50);
                var alertsTask = _adminApi.GetAdminSecurityAlertsAsync();

                await Task.WhenAll(userDetailsTask, allRolesTask, dashboardStatsTask, usersTask, alertsTask);

                // Pass all data to dashboard
                ViewBag.DashboardStats = await dashboardStatsTask;
                ViewBag.Users = (await usersTask).Success ? (await usersTask).Data?.Data ?? new List<UserDirectoryItem>() : new List<UserDirectoryItem>();
                ViewBag.Roles = (await allRolesTask).Success ? (await allRolesTask).Data?.Roles ?? new List<RoleItem>() : new List<RoleItem>();
                ViewBag.SecurityAlerts = (await alertsTask).Success ? (await alertsTask).Data?.Alerts ?? new List<SecurityAlert>() : new List<SecurityAlert>();

                // Add role management data
                ViewBag.RoleManagementUser = (await userDetailsTask).Success ? (await userDetailsTask).Data : null;
                ViewBag.AllAvailableRoles = (await allRolesTask).Success ? (await allRolesTask).Data?.Roles ?? new List<RoleItem>() : new List<RoleItem>();

                if (ViewBag.RoleManagementUser != null)
                {
                    ViewBag.SuccessMessage = $"Managing roles for user: {((UserDetailResponse)ViewBag.RoleManagementUser).FullName}";
                }
                else
                {
                    ViewBag.ErrorMessage = "User role management could not be loaded.";
                }

                return View("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load role management for user {UserId}", userId);
                TempData["ErrorMessage"] = "Failed to load role management: " + ex.Message;
                return RedirectToAction("Dashboard");
            }
        }

        /// <summary>
        /// Assign role to user - Pure MVC form submission
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignRoleToUser(int userId, int roleId)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.AssignUserRoleAsync(userId, roleId);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Role assigned successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} assigned role {roleId} to user {userId}");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to assign role: " + result.Error;
                    _logger.LogError("Failed to assign role {RoleId} to user {UserId}: {Error}", roleId, userId, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while assigning role {RoleId} to user {UserId}", roleId, userId);
                TempData["ErrorMessage"] = "Failed to assign role: " + ex.Message;
            }

            // Redirect back to role management for this user
            return await ShowUserRoles(userId);
        }

        /// <summary>
        /// Remove role from user - Pure MVC form submission  
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveRoleFromUser(int userId, int roleId)
        {
            var accessCheck = CheckAdminAccess();
            if (accessCheck != null) return accessCheck;

            try
            {
                var result = await _adminApi.RemoveUserRoleAsync(userId, roleId);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Role removed successfully.";
                    _logger.LogInformation($"Admin {ViewBag.UserId} removed role {roleId} from user {userId}");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to remove role: " + result.Error;
                    _logger.LogError("Failed to remove role {RoleId} from user {UserId}: {Error}", roleId, userId, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception while removing role {RoleId} from user {UserId}", roleId, userId);
                TempData["ErrorMessage"] = "Failed to remove role: " + ex.Message;
            }

            // Redirect back to role management for this user  
            return await ShowUserRoles(userId);
        }



    }
}
