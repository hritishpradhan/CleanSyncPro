using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Policies;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services
{
    public class RoleService : IRoleService
    {
        private readonly AppDbContext _context;
        private readonly IAuditLogService _auditLogService;

        public RoleService(AppDbContext context, IAuditLogService auditLogService)
        {
            _context = context;
            _auditLogService = auditLogService;
        }

        // Hierarchical role management
        public async Task<List<Role>> GetRoleHierarchyAsync()
        {
            return await _context.Roles
                .Select(r => new Role
                {
                    RoleId = r.RoleId,
                    RoleName = r.RoleName,
                    Description = r.Description,
                    Level = r.Level,
                    CanImpersonate = r.CanImpersonate,
                    ParentRoleId = r.ParentRoleId,
                    MinTenureDays = r.MinTenureDays,
                    MinPerformanceScore = r.MinPerformanceScore,
                    IsAutoAssignable = r.IsAutoAssignable
                })
                .OrderBy(r => r.Level)
                .ToListAsync();
        }


        public async Task<List<Role>> GetSubordinateRolesAsync(int roleId)
        {
            var role = await _context.Roles.FindAsync(roleId);
            if (role == null) return new List<Role>();

            return await _context.Roles
                .Where(r => r.Level > role.Level)
                .OrderBy(r => r.Level)
                .ToListAsync();
        }

        public async Task<Role> CreateRoleAsync(string roleName, string description, int level, int? parentRoleId = null, int? createdByUserId = null)
        {
            var existingRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleName.ToLower() == roleName.ToLower());
            if (existingRole != null)
                throw new Exception("Role already exists");

            if (parentRoleId.HasValue)
            {
                var parentRole = await _context.Roles.FindAsync(parentRoleId.Value);
                if (parentRole == null)
                    throw new Exception($"Parent role with ID {parentRoleId.Value} does not exist");

                if (parentRole.Level >= level)
                    throw new Exception("Parent role level must be lower than child role level");
            }

            var role = new Role
            {
                RoleName = roleName.ToLower(),
                Description = description,
                Level = level,
                ParentRoleId = parentRoleId,
                CanImpersonate = level <= 2
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            if (createdByUserId.HasValue && createdByUserId.Value > 0)
            {
                await _auditLogService.LogActionAsync(createdByUserId.Value, "ROLE_CREATED", $"Role: {roleName}, Level: {level}");
            }

            // RETURN CLEAN ROLE OBJECT WITHOUT NAVIGATION PROPERTIES
            return new Role
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Description = role.Description,
                Level = role.Level,
                ParentRoleId = role.ParentRoleId,
                CanImpersonate = role.CanImpersonate,
                MinTenureDays = role.MinTenureDays,
                MinPerformanceScore = role.MinPerformanceScore,
                IsAutoAssignable = role.IsAutoAssignable
            };
        }






        public async Task<bool> UpdateRoleHierarchyAsync(int roleId, int? newParentRoleId)
        {
            var role = await _context.Roles.FindAsync(roleId);
            if (role == null) return false;

            // Prevent circular hierarchy
            if (newParentRoleId.HasValue)
            {
                var parentRole = await _context.Roles.FindAsync(newParentRoleId.Value);
                if (parentRole == null || parentRole.Level >= role.Level)
                    return false;
            }

            role.ParentRoleId = newParentRoleId;
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(0, "ROLE_HIERARCHY_UPDATED", $"Role: {role.RoleName}");
            return true;
        }

        // Permission management
        public async Task<List<Permission>> GetRolePermissionsAsync(int roleId)
        {
            return await _context.RolePermissions
                .Where(rp => rp.RoleId == roleId)
                .Select(rp => rp.Permission)
                .ToListAsync();
        }

        public async Task<bool> AssignPermissionToRoleAsync(int roleId, int permissionId)
        {
            var existing = await _context.RolePermissions
                .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);

            if (existing != null) return true; // Already assigned

            var rolePermission = new RolePermission
            {
                RoleId = roleId,
                PermissionId = permissionId
            };

            _context.RolePermissions.Add(rolePermission);
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(0, "PERMISSION_ASSIGNED_TO_ROLE", $"RoleId: {roleId}, PermissionId: {permissionId}");
            return true;
        }

        public async Task<bool> RemovePermissionFromRoleAsync(int roleId, int permissionId)
        {
            var rolePermission = await _context.RolePermissions
                .FirstOrDefaultAsync(rp => rp.RoleId == roleId && rp.PermissionId == permissionId);

            if (rolePermission == null) return false;

            _context.RolePermissions.Remove(rolePermission);
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(0, "PERMISSION_REMOVED_FROM_ROLE", $"RoleId: {roleId}, PermissionId: {permissionId}");
            return true;
        }

        public async Task<List<Permission>> GetUserEffectivePermissionsAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return new List<Permission>();

            var tenureDays = (DateTime.UtcNow - user.HireDate).Days;
            var performanceScore = user.PerformanceScore;

            // Get role-based permissions
            var rolePermissions = user.UserRoles
                .SelectMany(ur => ur.Role.RolePermissions)
                .Select(rp => rp.Permission)
                .ToList();

            // Get dynamic permissions
            var allPermissions = await _context.Permissions.ToListAsync();
            var dynamicPermissions = allPermissions.Where(p =>
                PermissionMatrix.HasDynamicPermission(p.Name, tenureDays, performanceScore)).ToList();

            // Combine and return unique permissions
            rolePermissions.AddRange(dynamicPermissions);
            return rolePermissions.DistinctBy(p => p.PermissionId).ToList();
        }

        // Dynamic role assignment
        public async Task<bool> EvaluateAndAssignDynamicRolesAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null) return false;

            var tenureDays = (DateTime.UtcNow - user.HireDate).Days;
            var performanceScore = user.PerformanceScore;

            // Check if user qualifies for role upgrades
            var availableRoles = await _context.Roles
                .Where(r => r.IsAutoAssignable)
                .Where(r => !r.MinTenureDays.HasValue || tenureDays >= r.MinTenureDays)
                .Where(r => !r.MinPerformanceScore.HasValue || performanceScore >= r.MinPerformanceScore)
                .ToListAsync();

            var currentRoleIds = user.UserRoles.Select(ur => ur.RoleId).ToHashSet();
            var newAssignments = false;

            foreach (var role in availableRoles)
            {
                if (!currentRoleIds.Contains(role.RoleId))
                {
                    await AssignRoleToUserAsync(userId, role.RoleId, "SYSTEM_AUTO_ASSIGNMENT");
                    newAssignments = true;
                }
            }

            return newAssignments;
        }

        public async Task<List<Role>> GetEligibleRolesForUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return new List<Role>();

            var tenureDays = (DateTime.UtcNow - user.HireDate).Days;
            var performanceScore = user.PerformanceScore;

            return await _context.Roles
                .Where(r => !r.MinTenureDays.HasValue || tenureDays >= r.MinTenureDays)
                .Where(r => !r.MinPerformanceScore.HasValue || performanceScore >= r.MinPerformanceScore)
                .OrderBy(r => r.Level)
                .ToListAsync();
        }

        public async Task<bool> AssignRoleToUserAsync(int userId, int roleId, string assignedBy)
        {
            var existingAssignment = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (existingAssignment != null) return true; // Already assigned

            var userRole = new UserRole
            {
                UserId = userId,
                RoleId = roleId
            };

            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync();

            await _auditLogService.LogActionAsync(userId, "ROLE_ASSIGNED", $"RoleId: {roleId}, AssignedBy: {assignedBy}");
            return true;
        }

        public async Task<bool> RemoveRoleFromUserAsync(int userId, int roleId)
        {
            try
            {
                var userRole = await _context.UserRoles
                    .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

                if (userRole == null)
                {
                    // Log for debugging - role assignment doesn't exist
                    await _auditLogService.LogActionAsync(userId, "ROLE_REMOVE_FAILED", $"UserRole not found - UserId: {userId}, RoleId: {roleId}");
                    return false;
                }

                _context.UserRoles.Remove(userRole);
                await _context.SaveChangesAsync();

                await _auditLogService.LogActionAsync(userId, "ROLE_REMOVED", $"RoleId: {roleId}");
                return true;
            }
            catch (Exception ex)
            {
                // Log the actual error for debugging
                await _auditLogService.LogActionAsync(userId, "ROLE_REMOVE_ERROR", $"Error: {ex.Message}, UserId: {userId}, RoleId: {roleId}");
                return false;
            }
        }

        // Policy-based access control
        public async Task<AccessPolicyEvaluator.PolicyResult> EvaluateUserAccessAsync(int userId, string permission)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                return new AccessPolicyEvaluator.PolicyResult
                {
                    IsGranted = false,
                    Reason = "User not found"
                };
            }

            return AccessPolicyEvaluator.EvaluateAccess(user, user.UserRoles.Select(ur => ur.Role).ToList(), permission);
        }

        public async Task<bool> CanUserImpersonateAsync(int impersonatorId, int targetUserId)
        {
            var impersonator = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserId == impersonatorId);

            var target = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.UserId == targetUserId);

            if (impersonator == null || target == null) return false;

            var result = AccessPolicyEvaluator.CanImpersonate(
                impersonator, impersonator.UserRoles.Select(ur => ur.Role).ToList(),
                target, target.UserRoles.Select(ur => ur.Role).ToList());

            return result.IsGranted;
        }

        // Role analytics
        public async Task<Dictionary<string, int>> GetRoleDistributionAsync()
        {
            return await _context.UserRoles
                .Include(ur => ur.Role)
                .GroupBy(ur => ur.Role.RoleName)
                .ToDictionaryAsync(g => g.Key, g => g.Count());
        }

        public async Task<List<User>> GetUsersInRoleAsync(string roleName)
        {
            return await _context.UserRoles
                .Include(ur => ur.Role)
                .Include(ur => ur.User)
                .Where(ur => ur.Role.RoleName.ToLower() == roleName.ToLower())
                .Select(ur => ur.User)
                .ToListAsync();
        }
    }
}
