using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Controllers
{
    [ApiController]
    [Route("api/security")]
    [Authorize]
    public class SecurityController : ControllerBase
    {
        private readonly ISecurityService _securityService;
        private readonly ISessionService _sessionService;
        private readonly AppDbContext _context;
        public SecurityController(ISecurityService securityService, ISessionService sessionService, AppDbContext context)
        {
            _securityService = securityService;
            _sessionService = sessionService;
            _context = context;
        }

        // Password management endpoints
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                await _securityService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);

                return Ok(new { message = "Password changed successfully" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("password-history")]
        public async Task<IActionResult> GetPasswordHistory()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var passwordHistory = await _securityService.GetPasswordHistoryAsync(userId);

                return Ok(new
                {
                    passwordHistory = passwordHistory.Select(ph => new {
                        ph.CreatedAt,
                        ph.IsBreached,
                        ph.BreachDetectedAt
                    }).ToList()
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("check-password-breach")]
        public async Task<IActionResult> CheckPasswordBreach([FromBody] CheckPasswordBreachRequest request)
        {
            try
            {
                var isBreached = await _securityService.IsPasswordBreachedAsync(request.Password);

                return Ok(new
                {
                    isBreached,
                    message = isBreached ? "This password has been found in data breaches" : "Password appears safe"
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Security question management
        [HttpPost("security-question")]
        public async Task<IActionResult> SetSecurityQuestion([FromBody] SetSecurityQuestionRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var success = await _securityService.SetSecurityQuestionAsync(userId, request.Question, request.Answer);

                if (success)
                    return Ok(new { message = "Security question set successfully" });
                else
                    return BadRequest(new { message = "Failed to set security question" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("security-question")]
        public async Task<IActionResult> GetSecurityQuestion()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var question = await _securityService.GetSecurityQuestionAsync(userId);

                return Ok(new
                {
                    question,
                    hasSecurityQuestion = !string.IsNullOrEmpty(question)
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("verify-security-answer")]
        public async Task<IActionResult> VerifySecurityAnswer([FromBody] VerifySecurityAnswerRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var isValid = await _securityService.VerifySecurityAnswerAsync(userId, request.Answer);

                return Ok(new
                {
                    isValid,
                    message = isValid ? "Security answer verified" : "Incorrect security answer"
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Account security status
        [HttpGet("account-status")]
        public async Task<IActionResult> GetAccountSecurityStatus()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var isLocked = await _securityService.IsAccountLockedAsync(userId);
                var isUnderReview = await _securityService.IsUserUnderSecurityReviewAsync(userId);
                var unresolvedAlerts = await _sessionService.GetUnresolvedAlertsAsync(userId);

                return Ok(new
                {
                    userId,
                    isAccountLocked = isLocked,
                    isUnderSecurityReview = isUnderReview,
                    unresolvedAlertsCount = unresolvedAlerts.Count,
                    securityStatus = isLocked ? "LOCKED" : isUnderReview ? "UNDER_REVIEW" : "ACTIVE"
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Session security endpoints
        [HttpGet("active-sessions")]
        public async Task<IActionResult> GetActiveSessions()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var sessions = await _sessionService.GetSessionInfoAsync(userId);

                return Ok(new
                {
                    sessions,
                    count = sessions.Count
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("revoke-session/{sessionId}")]
        public async Task<IActionResult> RevokeSession(int sessionId)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                // Find and revoke the session
                var session = await _context.Sessions
                    .FirstOrDefaultAsync(s => s.SessionId == sessionId && s.UserId == userId);

                if (session == null)
                    return NotFound(new { message = "Session not found" });

                // Mark session as revoked and remove from active status
                session.IsRevoked = true;
                session.ExpiresAt = DateTime.UtcNow; // Set expiry to now to make it inactive

                await _context.SaveChangesAsync();

                // Also call the session service method if it exists
                var success = await _sessionService.RevokeSessionAsync(userId, sessionId);

                return Ok(new { message = "Session revoked successfully and removed from active sessions" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpPost("logout-all-devices")]
        public async Task<IActionResult> LogoutAllDevices()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                var currentToken = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

                var success = await _sessionService.RevokeAllOtherSessionsAsync(userId, currentToken);

                return Ok(new
                {
                    message = success ? "All other sessions revoked successfully" : "No other sessions found",
                    sessionsRevoked = success
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Security alerts management
        [HttpGet("security-alerts")]
        public async Task<IActionResult> GetSecurityAlerts()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var alerts = await _sessionService.GetUnresolvedAlertsAsync(userId);

                return Ok(new
                {
                    alerts = alerts.Select(a => new {
                        a.SecurityAlertId,
                        a.AlertType,
                        a.Description,
                        a.IpAddress,
                        a.Location,
                        a.AlertTime,
                        a.IsResolved
                    }).ToList(),
                    count = alerts.Count
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Security analytics for user
        [HttpGet("analytics")]
        public async Task<IActionResult> GetSecurityAnalytics()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var analytics = await _sessionService.GetSessionAnalyticsAsync(userId);

                return Ok(new
                {
                    userId,
                    analytics
                });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Emergency security lockdown (self-initiated)
        [HttpPost("emergency-lockdown")]
        public async Task<IActionResult> InitiateEmergencyLockdown([FromBody] EmergencyLockdownRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var success = await _securityService.InitiateSecurityLockdownAsync(userId,
                    $"User-initiated emergency lockdown: {request.Reason}");

                if (success)
                    return Ok(new { message = "Emergency security lockdown initiated. Account locked and all sessions revoked." });
                else
                    return BadRequest(new { message = "Failed to initiate emergency lockdown" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Secret rotation endpoints (for user's own secrets)
        [HttpPost("rotate-totp-secret")]
        public async Task<IActionResult> RotateTotpSecret()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var success = await _securityService.UpdateTotpSecretAsync(userId);

                if (success)
                    return Ok(new { message = "TOTP secret rotated successfully. Please re-setup your authenticator app." });
                else
                    return BadRequest(new { message = "Failed to rotate TOTP secret" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("rotate-backup-codes")]
        public async Task<IActionResult> RotateBackupCodes()
        {
            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

                var success = await _securityService.RotateBackupCodesAsync(userId);

                if (success)
                    return Ok(new { message = "Backup codes rotated successfully. Please generate new backup codes." });
                else
                    return BadRequest(new { message = "Failed to rotate backup codes" });
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    // DTOs for security endpoints
    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }

    public class CheckPasswordBreachRequest
    {
        public string Password { get; set; }
    }

    public class SetSecurityQuestionRequest
    {
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    public class VerifySecurityAnswerRequest
    {
        public string Answer { get; set; }
    }

    public class EmergencyLockdownRequest
    {
        public string Reason { get; set; }
    }
}
