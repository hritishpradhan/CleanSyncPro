using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Policies;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces
{
    public interface IRoleService
    {
        // Hierarchical role management
        Task<List<Role>> GetRoleHierarchyAsync();
        Task<List<Role>> GetSubordinateRolesAsync(int roleId);
        Task<Role> CreateRoleAsync(string roleName, string description, int level, int? parentRoleId = null , int? adminId=null);
        Task<bool> UpdateRoleHierarchyAsync(int roleId, int? newParentRoleId);

        // Permission management
        Task<List<Permission>> GetRolePermissionsAsync(int roleId);
        Task<bool> AssignPermissionToRoleAsync(int roleId, int permissionId);
        Task<bool> RemovePermissionFromRoleAsync(int roleId, int permissionId);
        Task<List<Permission>> GetUserEffectivePermissionsAsync(int userId);

        // Dynamic role assignment
        Task<bool> EvaluateAndAssignDynamicRolesAsync(int userId);
        Task<List<Role>> GetEligibleRolesForUserAsync(int userId);
        Task<bool> AssignRoleToUserAsync(int userId, int roleId, string assignedBy);
        Task<bool> RemoveRoleFromUserAsync(int userId, int roleId);

        // Policy-based access control
        Task<AccessPolicyEvaluator.PolicyResult> EvaluateUserAccessAsync(int userId, string permission);
        Task<bool> CanUserImpersonateAsync(int impersonatorId, int targetUserId);

        // Role analytics
        Task<Dictionary<string, int>> GetRoleDistributionAsync();
        Task<List<User>> GetUsersInRoleAsync(string roleName);
    }
}
