using System.Collections.Generic;
using System.Linq;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Policies
{
    public static class RoleHierarchy
    {
        // Role hierarchy levels (lower number = higher authority)
        private static readonly Dictionary<string, int> RoleLevels = new()
        {
            { "admin", 1 },
            { "supervisor", 2 },
            { "worker", 3 },
            { "consumer", 4 }
        };

        // Role inheritance mapping (who inherits from whom)
        private static readonly Dictionary<string, List<string>> RoleInheritance = new()
        {
            { "admin", new List<string> { "supervisor", "worker", "consumer" } },
            { "supervisor", new List<string> { "worker", "consumer" } },
            { "worker", new List<string> { "consumer" } },
            { "consumer", new List<string>() }
        };

        public static int GetRoleLevel(string roleName)
        {
            return RoleLevels.GetValueOrDefault(roleName?.ToLower(), 999);
        }

        public static bool CanImpersonate(string impersonatorRole, string targetRole)
        {
            var impersonatorLevel = GetRoleLevel(impersonatorRole);
            var targetLevel = GetRoleLevel(targetRole);

            return impersonatorLevel < targetLevel; // Can only impersonate lower-level roles
        }

        public static List<string> GetInheritedRoles(string roleName)
        {
            return RoleInheritance.GetValueOrDefault(roleName?.ToLower(), new List<string>());
        }

        public static bool HasRoleOrHigher(string userRole, string requiredRole)
        {
            var userLevel = GetRoleLevel(userRole);
            var requiredLevel = GetRoleLevel(requiredRole);

            return userLevel <= requiredLevel;
        }

        public static List<string> GetSuperiorRoles(string roleName)
        {
            var currentLevel = GetRoleLevel(roleName);
            return RoleLevels
                .Where(kvp => kvp.Value < currentLevel)
                .Select(kvp => kvp.Key)
                .ToList();
        }

        public static List<string> GetSubordinateRoles(string roleName)
        {
            return GetInheritedRoles(roleName);
        }
    }
}
