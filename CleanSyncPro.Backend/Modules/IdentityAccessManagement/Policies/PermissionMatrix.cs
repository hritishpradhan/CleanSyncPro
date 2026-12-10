using System.Collections.Generic;
using System.Linq;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Policies
{
    public static class PermissionMatrix
    {
        // Core system permissions mapped to minimum required role levels
        private static readonly Dictionary<string, int> PermissionRequirements = new()
        {
            // System Administration (Admin only)
            { "IMPERSONATE_USERS", 1 },
            { "MANAGE_SYSTEM_SETTINGS", 1 },
            { "VIEW_AUDIT_LOGS", 1 },
            { "MANAGE_ROLES_PERMISSIONS", 1 },
            { "ACCESS_ADMIN_PANEL", 1 },
            
            // User Management (Supervisor and above)
            { "CREATE_USERS", 2 },
            { "UPDATE_USERS", 2 },
            { "DELETE_USERS", 2 },
            { "VIEW_ALL_USERS", 2 },
            { "RESET_USER_PASSWORDS", 2 },
            { "MANAGE_USER_ROLES", 2 },
            
            // Task Management (Worker and above)
            { "CREATE_TASKS", 3 },
            { "UPDATE_TASKS", 3 },
            { "DELETE_OWN_TASKS", 3 },
            { "ASSIGN_TASKS", 3 },
            { "VIEW_ASSIGNED_TASKS", 3 },
            
            // Profile and Basic Access (Consumer and above)
            { "VIEW_OWN_PROFILE", 4 },
            { "UPDATE_OWN_PROFILE", 4 },
            { "CHANGE_OWN_PASSWORD", 4 },
            { "VIEW_DASHBOARD", 4 },
            { "ACCESS_BASIC_FEATURES", 4 }
        };

        // Dynamic permissions based on tenure and performance
        private static readonly Dictionary<string, (int minTenureDays, decimal minPerformance)> DynamicPermissions = new()
        {
            { "CREATE_ADVANCED_TASKS", (90, 3.5m) },
            { "ACCESS_ANALYTICS", (180, 4.0m) },
            { "MENTOR_NEW_USERS", (365, 4.5m) },
            { "PARTICIPATE_IN_REVIEWS", (180, 3.0m) }
        };

        public static bool HasPermission(string roleName, string permission)
        {
            var userRoleLevel = RoleHierarchy.GetRoleLevel(roleName);
            var requiredLevel = PermissionRequirements.GetValueOrDefault(permission, 1);

            return userRoleLevel <= requiredLevel;
        }

        public static bool HasDynamicPermission(string permission, int tenureDays, decimal performanceScore)
        {
            if (!DynamicPermissions.ContainsKey(permission))
                return false;

            var (minTenure, minPerformance) = DynamicPermissions[permission];
            return tenureDays >= minTenure && performanceScore >= minPerformance;
        }

        public static List<string> GetUserPermissions(string roleName, int tenureDays, decimal performanceScore)
        {
            var roleLevel = RoleHierarchy.GetRoleLevel(roleName);

            // Get role-based permissions
            var rolePermissions = PermissionRequirements
                .Where(kvp => roleLevel <= kvp.Value)
                .Select(kvp => kvp.Key)
                .ToList();

            // Add dynamic permissions if criteria met
            var dynamicPermissions = DynamicPermissions
                .Where(kvp => tenureDays >= kvp.Value.minTenureDays && performanceScore >= kvp.Value.minPerformance)
                .Select(kvp => kvp.Key);

            rolePermissions.AddRange(dynamicPermissions);

            return rolePermissions.Distinct().ToList();
        }

        public static List<string> GetAllPermissions()
        {
            var allPermissions = new List<string>();
            allPermissions.AddRange(PermissionRequirements.Keys);
            allPermissions.AddRange(DynamicPermissions.Keys);
            return allPermissions.Distinct().ToList();
        }
    }
}
