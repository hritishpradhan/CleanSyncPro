using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Controllers
{
    [ApiController]
    [Route("api/user-directory")]
    [Authorize]
    public class UserDirectoryController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IRoleService _roleService;

        public UserDirectoryController(AppDbContext context, IRoleService roleService)
        {
            _context = context;
            _roleService = roleService;
        }

        // User directory API with pagination
        [HttpGet]
        public async Task<IActionResult> GetUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string search = "",
            [FromQuery] string role = "",
            [FromQuery] bool includeInactive = false)
        {
            try
            {
                var query = _context.Users
                    .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                    .AsQueryable();

                // Apply filters
                if (!includeInactive)
                    query = query.Where(u => u.IsActive);

                if (!string.IsNullOrEmpty(search))
                    query = query.Where(u =>
                        u.FullName.Contains(search) ||
                        u.Email.Contains(search));

                if (!string.IsNullOrEmpty(role))
                    query = query.Where(u =>
                        u.UserRoles.Any(ur => ur.Role.RoleName.ToLower() == role.ToLower()));

                // Get total count for pagination
                var totalCount = await query.CountAsync();

                // Apply pagination
                var users = await query
                    .OrderBy(u => u.FullName)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UserDirectoryItem
                    {
                        UserId = u.UserId,
                        FullName = u.FullName,
                        Email = u.Email,
                        Phone = u.Phone,
                        IsActive = u.IsActive,
                        IsAccountLocked = u.IsAccountLocked,
                        CreatedAt = u.CreatedAt,
                        LastLoginAt = u.LastLoginAt,
                        Roles = u.UserRoles.Select(ur => ur.Role.RoleName).ToList(),
                        TenureDays = (DateTime.UtcNow - u.HireDate).Days,
                        PerformanceScore = u.PerformanceScore
                    })
                    .ToListAsync();

                var response = new PaginatedResponse<UserDirectoryItem>
                {
                    Data = users,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                    HasNextPage = page * pageSize < totalCount,
                    HasPreviousPage = page > 1
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Get specific user details
        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUser(int userId)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.UserId == userId);

                if (user == null)
                    return NotFound(new { message = "User not found" });

                var userDetail = new UserDetailResponse
                {
                    UserId = user.UserId,
                    FullName = user.FullName,
                    Email = user.Email,
                    Phone = user.Phone,
                    IsActive = user.IsActive,
                    IsAccountLocked = user.IsAccountLocked,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    LastPasswordChangeAt = user.LastPasswordChangeAt,
                    HireDate = user.HireDate,
                    PerformanceScore = user.PerformanceScore,
                    FailedLoginAttempts = user.FailedLoginAttempts,
                    LockedUntil = user.LockedUntil,
                    Roles = user.UserRoles.Select(ur => new UserRoleInfo
                    {
                        RoleId = ur.Role.RoleId,
                        RoleName = ur.Role.RoleName,
                        Description = ur.Role.Description,
                        Level = ur.Role.Level
                    }).ToList(),
                    TenureDays = (DateTime.UtcNow - user.HireDate).Days,
                    HasSecurityQuestion = !string.IsNullOrEmpty(user.SecurityQuestion)
                };

                return Ok(userDetail);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Get user permissions
        [HttpGet("{userId}/permissions")]
        public async Task<IActionResult> GetUserPermissions(int userId)
        {
            try
            {
                var permissions = await _roleService.GetUserEffectivePermissionsAsync(userId);

                return Ok(new
                {
                    userId,
                    permissions = permissions.Select(p => new
                    {
                        p.PermissionId,
                        p.Name,
                        p.Description,
                        p.Module,
                        p.Category
                    }).ToList(),
                    count = permissions.Count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Get user active sessions
        [HttpGet("{userId}/sessions")]
        [Authorize(Roles = "admin,supervisor")]
        public async Task<IActionResult> GetUserSessions(int userId)
        {
            try
            {
                var sessions = await _context.Sessions
                    .Where(s => s.UserId == userId && !s.IsRevoked && s.ExpiresAt > DateTime.UtcNow)
                    .OrderByDescending(s => s.LastActivity)
                    .Select(s => new SessionSummary
                    {
                        SessionId = s.SessionId,
                        IpAddress = s.IpAddress,
                        Location = $"{s.City}, {s.Country}",
                        UserAgent = s.UserAgent,
                        CreatedAt = s.CreatedAt,
                        LastActivity = s.LastActivity,
                        DeviceFingerprint = s.DeviceFingerprint
                    })
                    .ToListAsync();

                return Ok(new { userId, sessions, count = sessions.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Get user security alerts
        [HttpGet("{userId}/security-alerts")]
        [Authorize(Roles = "admin,supervisor")]
        public async Task<IActionResult> GetUserSecurityAlerts(int userId)
        {
            try
            {
                var alerts = await _context.SecurityAlerts
                    .Where(sa => sa.UserId == userId)
                    .OrderByDescending(sa => sa.AlertTime)
                    .Take(20)
                    .Select(sa => new SecurityAlertSummary
                    {
                        SecurityAlertId = sa.SecurityAlertId,
                        AlertType = sa.AlertType,
                        Description = sa.Description,
                        IpAddress = sa.IpAddress,
                        Location = sa.Location,
                        IsResolved = sa.IsResolved,
                        AlertTime = sa.AlertTime
                    })
                    .ToListAsync();

                return Ok(new { userId, alerts, count = alerts.Count });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Search users with advanced filters
        [HttpPost("search")]
        public async Task<IActionResult> SearchUsers([FromBody] UserSearchRequest request)
        {
            try
            {
                var query = _context.Users
                    .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                    .AsSplitQuery() // Fix EF Core warning
                    .AsQueryable();

                // Apply simple filters that can be translated to SQL
                if (!string.IsNullOrEmpty(request.FullName))
                    query = query.Where(u => u.FullName.Contains(request.FullName));

                if (!string.IsNullOrEmpty(request.Email))
                    query = query.Where(u => u.Email.Contains(request.Email));

                if (request.Roles?.Any() == true)
                    query = query.Where(u => u.UserRoles.Any(ur => request.Roles.Contains(ur.Role.RoleName)));

                if (request.IsActive.HasValue)
                    query = query.Where(u => u.IsActive == request.IsActive.Value);

                // FIX 1: Replace IsAccountLocked with LockedUntil field
                if (request.IsLocked.HasValue)
                {
                    if (request.IsLocked.Value)
                    {
                        // User IS locked: LockedUntil exists and is in the future
                        query = query.Where(u => u.LockedUntil.HasValue && u.LockedUntil.Value > DateTime.UtcNow);
                    }
                    else
                    {
                        // User is NOT locked: LockedUntil is null or in the past
                        query = query.Where(u => !u.LockedUntil.HasValue || u.LockedUntil.Value <= DateTime.UtcNow);
                    }
                }

                if (request.CreatedAfter.HasValue)
                    query = query.Where(u => u.CreatedAt >= request.CreatedAfter.Value);

                if (request.CreatedBefore.HasValue)
                    query = query.Where(u => u.CreatedAt <= request.CreatedBefore.Value);

                if (request.MinPerformanceScore.HasValue)
                    query = query.Where(u => u.PerformanceScore >= request.MinPerformanceScore.Value);

                // FIX 2: Move complex date calculations to client-side
                // First, get the data with simple SQL queries
                var baseUsers = await query
                    .Select(u => new
                    {
                        u.UserId,
                        u.FullName,
                        u.Email,
                        u.IsActive,
                        u.CreatedAt,
                        u.HireDate,
                        u.PerformanceScore,
                        u.LockedUntil,
                        UserRoles = u.UserRoles.Select(ur => ur.Role.RoleName).ToList()
                    })
                    .ToListAsync(); // This executes the SQL query

                // FIX 3: Apply complex filters in memory (client-side)
                var filteredUsers = baseUsers.AsEnumerable();

                // Apply tenure filter in memory
                if (request.MinTenureDays.HasValue)
                {
                    filteredUsers = filteredUsers.Where(u =>
                        (DateTime.UtcNow - u.HireDate).Days >= request.MinTenureDays.Value);
                }

                // Apply sorting in memory
                filteredUsers = request.SortBy?.ToLower() switch
                {
                    "fullname" => request.SortDescending
                        ? filteredUsers.OrderByDescending(u => u.FullName)
                        : filteredUsers.OrderBy(u => u.FullName),
                    "email" => request.SortDescending
                        ? filteredUsers.OrderByDescending(u => u.Email)
                        : filteredUsers.OrderBy(u => u.Email),
                    "createdat" => request.SortDescending
                        ? filteredUsers.OrderByDescending(u => u.CreatedAt)
                        : filteredUsers.OrderBy(u => u.CreatedAt),
                    "performance" => request.SortDescending
                        ? filteredUsers.OrderByDescending(u => u.PerformanceScore)
                        : filteredUsers.OrderBy(u => u.PerformanceScore),
                    _ => filteredUsers.OrderBy(u => u.FullName)
                };

                // Get total count after all filtering
                var totalCount = filteredUsers.Count();

                // Apply pagination and create final result
                var pagedUsers = filteredUsers
                    .Skip((request.Page - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .Select(u => new UserSearchResult
                    {
                        UserId = u.UserId,
                        FullName = u.FullName,
                        Email = u.Email,
                        IsActive = u.IsActive,
                        IsAccountLocked = u.LockedUntil.HasValue && u.LockedUntil.Value > DateTime.UtcNow,
                        CreatedAt = u.CreatedAt,
                        TenureDays = (DateTime.UtcNow - u.HireDate).Days,
                        PerformanceScore = u.PerformanceScore,
                        Roles = u.UserRoles
                    })
                    .ToList();

                var response = new PaginatedResponse<UserSearchResult>
                {
                    Data = pagedUsers,
                    Page = request.Page,
                    PageSize = request.PageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling((double)totalCount / request.PageSize),
                    HasNextPage = request.Page * request.PageSize < totalCount,
                    HasPreviousPage = request.Page > 1
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

        // Response DTOs
        public class UserDirectoryItem
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public bool IsAccountLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public int TenureDays { get; set; }
        public decimal PerformanceScore { get; set; }
    }

    public class UserDetailResponse
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool IsActive { get; set; }
        public bool IsAccountLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime? LastPasswordChangeAt { get; set; }
        public DateTime HireDate { get; set; }
        public decimal PerformanceScore { get; set; }
        public int FailedLoginAttempts { get; set; }
        public DateTime? LockedUntil { get; set; }
        public List<UserRoleInfo> Roles { get; set; } = new List<UserRoleInfo>();
        public int TenureDays { get; set; }
        public bool HasSecurityQuestion { get; set; }
    }

    public class UserRoleInfo
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public int Level { get; set; }
    }

    public class SessionSummary
    {
        public int SessionId { get; set; }
        public string IpAddress { get; set; }
        public string Location { get; set; }
        public string UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime LastActivity { get; set; }
        public string DeviceFingerprint { get; set; }
    }

    public class SecurityAlertSummary
    {
        public int SecurityAlertId { get; set; }
        public string AlertType { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }
        public string Location { get; set; }
        public bool IsResolved { get; set; }
        public DateTime AlertTime { get; set; }
    }

    public class UserSearchRequest
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public List<string> Roles { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsLocked { get; set; }
        public DateTime? CreatedAfter { get; set; }
        public DateTime? CreatedBefore { get; set; }
        public int? MinTenureDays { get; set; }
        public decimal? MinPerformanceScore { get; set; }
        public string SortBy { get; set; } = "FullName";
        public bool SortDescending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class UserSearchResult
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public bool IsAccountLocked { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TenureDays { get; set; }
        public decimal PerformanceScore { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }

    public class PaginatedResponse<T>
    {
        public List<T> Data { get; set; } = new List<T>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasNextPage { get; set; }
        public bool HasPreviousPage { get; set; }
    }
}
