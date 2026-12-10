using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IRoleService _roleService;
        private readonly ISessionService _sessionService;
        private readonly ISecurityService _securityService;

        public AdminController(
            IAuthService authService,
            IRoleService roleService,
            ISessionService sessionService,
            ISecurityService securityService)
        {
            _authService = authService;
            _roleService = roleService;
            _sessionService = sessionService;
            _securityService = securityService;
        }

        // Admin impersonation functionality
        [HttpPost("impersonate")]
        public async Task<IActionResult> ImpersonateUser([FromBody] ImpersonateUserRequest request)
        {
            try
            {
                var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                // Check if admin can impersonate target user
                var canImpersonate = await _roleService.CanUserImpersonateAsync(adminId, request.TargetUserId);
                if (!canImpersonate)
                    return Forbid("Insufficient privileges to impersonate this user");

                // Start impersonation (this would be implemented in AuthService)
                var impersonationResult = await StartImpersonationAsync(adminId, request.TargetUserId, request.Reason);

                return Ok(impersonationResult);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("end-impersonation")]
        public async Task<IActionResult> EndImpersonation()
        {
            try
            {
                var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                // End impersonation logic would go here
                await EndImpersonationAsync(adminId);

                return Ok(new { message = "Impersonation ended successfully" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Role management endpoints
        [HttpPost("roles")]
        public async Task<IActionResult> CreateRole([FromBody] CreateRoleRequest request)
        {
            try
            {
                var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var role = await _roleService.CreateRoleAsync(
                    request.RoleName,
                    request.Description,
                    request.Level,
                    request.ParentRoleId, adminId);

                return Ok(new { role, message = "Role created successfully" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("roles/hierarchy")]
        public async Task<IActionResult> GetRoleHierarchy()
        {
            try
            {
                var roles = await _roleService.GetRoleHierarchyAsync();
                return Ok(new { roles });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("users/{userId}/roles/{roleId}")]
        public async Task<IActionResult> AssignRoleToUser(int userId, int roleId)
        {
            try
            {
                var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var adminEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "system";

                var success = await _roleService.AssignRoleToUserAsync(userId, roleId, $"Admin: {adminEmail}");

                if (success)
                    return Ok(new { message = "Role assigned successfully" });
                else
                    return BadRequest(new { message = "Failed to assign role" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("users/{userId}/roles/{roleId}")]
        public async Task<IActionResult> RemoveRoleFromUser(int userId, int roleId)
        {
            try
            {
                var success = await _roleService.RemoveRoleFromUserAsync(userId, roleId);

                if (success)
                    return Ok(new { message = "Role removed successfully" });
                else
                    return BadRequest(new { message = "Failed to remove role" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // User management endpoints
        [HttpPost("users/{userId}/lock")]
        public async Task<IActionResult> LockUserAccount(int userId, [FromBody] LockAccountRequest request)
        {
            try
            {
                var success = await _securityService.LockAccountAsync(userId, request.Reason, request.DurationMinutes);

                if (success)
                    return Ok(new { message = "Account locked successfully" });
                else
                    return BadRequest(new { message = "Failed to lock account" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("users/{userId}/unlock")]
        public async Task<IActionResult> UnlockUserAccount(int userId, [FromBody] UnlockAccountRequest request)
        {
            try
            {
                var success = await _securityService.UnlockAccountAsync(userId, request.Reason);

                if (success)
                    return Ok(new { message = "Account unlocked successfully" });
                else
                    return BadRequest(new { message = "Failed to unlock account" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("users/{userId}/force-logout")]
        public async Task<IActionResult> ForceLogoutUser(int userId, [FromBody] ForceLogoutRequest request)
        {
            try
            {
                var success = await _sessionService.ForceLogoutUserAsync(userId, request.Reason);

                if (success)
                    return Ok(new { message = "User logged out from all devices" });
                else
                    return Ok(new { message = "User had no active sessions" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Security monitoring endpoints
        [HttpGet("security-alerts")]
        public async Task<IActionResult> GetCriticalSecurityAlerts()
        {
            try
            {
                var alerts = await _securityService.GetCriticalSecurityAlertsAsync();
                return Ok(new { alerts });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("security-alerts/{alertId}/resolve")]
        public async Task<IActionResult> ResolveSecurityAlert(int alertId)
        {
            try
            {
                var success = await _sessionService.ResolveSecurityAlertAsync(alertId);

                if (success)
                    return Ok(new { message = "Security alert resolved" });
                else
                    return NotFound(new { message = "Security alert not found" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Analytics and reporting
        [HttpGet("analytics/role-distribution")]
        public async Task<IActionResult> GetRoleDistribution()
        {
            try
            {
                var distribution = await _roleService.GetRoleDistributionAsync();
                return Ok(new { roleDistribution = distribution });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("analytics/roles/{roleName}/users")]
        public async Task<IActionResult> GetUsersInRole(string roleName)
        {
            try
            {
                var users = await _roleService.GetUsersInRoleAsync(roleName);
                return Ok(new { users, count = users.Count });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // System maintenance
        [HttpPost("maintenance/cleanup-expired-sessions")]
        public async Task<IActionResult> CleanupExpiredSessions()
        {
            try
            {
                await _sessionService.CleanupExpiredSessionsAsync();
                return Ok(new { message = "Expired sessions cleaned up successfully" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("maintenance/cleanup-expired-locks")]
        public async Task<IActionResult> CleanupExpiredLocks()
        {
            try
            {
                await _securityService.CleanupExpiredLocksAsync();
                return Ok(new { message = "Expired distributed locks cleaned up successfully" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Helper methods (these would be implemented in AuthService)
        private async Task<object> StartImpersonationAsync(int adminId, int targetUserId, string reason)
        {
            // This would be implemented in AuthService
            return new { message = "Impersonation started", targetUserId, reason };
        }

        private async Task EndImpersonationAsync(int adminId)
        {
            // This would be implemented in AuthService
            await Task.CompletedTask;
        }
    }

    // DTOs for admin endpoints
    public class ImpersonateUserRequest
    {
        public int TargetUserId { get; set; }
        public string Reason { get; set; }
    }

    public class CreateRoleRequest
    {
        public string RoleName { get; set; }
        public string Description { get; set; }
        public int Level { get; set; }
        public int? ParentRoleId { get; set; }
    }

    public class LockAccountRequest
    {
        public string Reason { get; set; }
        public int DurationMinutes { get; set; } = 30;
    }

    public class UnlockAccountRequest
    {
        public string Reason { get; set; }
    }

    public class ForceLogoutRequest
    {
        public string Reason { get; set; }
    }
}
