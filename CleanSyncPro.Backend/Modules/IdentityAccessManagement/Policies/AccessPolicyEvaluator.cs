using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Policies
{
    public class AccessPolicyEvaluator
    {
        // Policy evaluation results
        public class PolicyResult
        {
            public bool IsGranted { get; set; }
            public string Reason { get; set; }
            public List<string> GrantedPermissions { get; set; } = new();
            public List<string> DeniedPermissions { get; set; } = new();
        }

        // Evaluate user access based on roles, permissions, and dynamic criteria
        public static PolicyResult EvaluateAccess(User user, List<Role> userRoles, string requestedPermission)
        {
            var result = new PolicyResult();

            // Calculate user metrics
            var tenureDays = (DateTime.UtcNow - user.HireDate).Days;
            var performanceScore = user.PerformanceScore;

            // Check if account is locked or inactive
            if (!user.IsActive || user.IsAccountLocked)
            {
                result.IsGranted = false;
                result.Reason = user.IsAccountLocked ? "Account is locked" : "Account is inactive";
                return result;
            }

            // Get highest role level
            var highestRole = userRoles.OrderBy(r => r.Level).FirstOrDefault();
            if (highestRole == null)
            {
                result.IsGranted = false;
                result.Reason = "No roles assigned";
                return result;
            }

            // Check role-based permissions
            var hasRolePermission = PermissionMatrix.HasPermission(highestRole.RoleName, requestedPermission);

            // Check dynamic permissions
            var hasDynamicPermission = PermissionMatrix.HasDynamicPermission(requestedPermission, tenureDays, performanceScore);

            // Grant if either role or dynamic criteria are met
            result.IsGranted = hasRolePermission || hasDynamicPermission;

            if (result.IsGranted)
            {
                result.Reason = hasRolePermission
                    ? $"Granted by role: {highestRole.RoleName}"
                    : $"Granted by tenure ({tenureDays} days) and performance ({performanceScore})";
                result.GrantedPermissions.Add(requestedPermission);
            }
            else
            {
                result.Reason = $"Insufficient privileges. Role: {highestRole.RoleName}, Tenure: {tenureDays} days, Performance: {performanceScore}";
                result.DeniedPermissions.Add(requestedPermission);
            }

            return result;
        }

        // Evaluate bulk permissions for a user
        public static PolicyResult EvaluateBulkAccess(User user, List<Role> userRoles, List<string> requestedPermissions)
        {
            var result = new PolicyResult();

            foreach (var permission in requestedPermissions)
            {
                var singleResult = EvaluateAccess(user, userRoles, permission);

                if (singleResult.IsGranted)
                    result.GrantedPermissions.Add(permission);
                else
                    result.DeniedPermissions.Add(permission);
            }

            result.IsGranted = result.GrantedPermissions.Any();
            result.Reason = $"Granted: {result.GrantedPermissions.Count}, Denied: {result.DeniedPermissions.Count}";

            return result;
        }

        // Check if user can impersonate target user
        public static PolicyResult CanImpersonate(User impersonator, List<Role> impersonatorRoles, User target, List<Role> targetRoles)
        {
            var result = new PolicyResult();

            // Must have impersonation permission
            var hasImpersonatePermission = EvaluateAccess(impersonator, impersonatorRoles, "IMPERSONATE_USERS");
            if (!hasImpersonatePermission.IsGranted)
            {
                result.IsGranted = false;
                result.Reason = "No impersonation permission";
                return result;
            }

            // Cannot impersonate self
            if (impersonator.UserId == target.UserId)
            {
                result.IsGranted = false;
                result.Reason = "Cannot impersonate self";
                return result;
            }

            // Check role hierarchy
            var impersonatorHighestRole = impersonatorRoles.OrderBy(r => r.Level).FirstOrDefault();
            var targetHighestRole = targetRoles.OrderBy(r => r.Level).FirstOrDefault();

            if (impersonatorHighestRole == null || targetHighestRole == null)
            {
                result.IsGranted = false;
                result.Reason = "Missing role information";
                return result;
            }

            // Can only impersonate lower-level roles
            if (impersonatorHighestRole.Level >= targetHighestRole.Level)
            {
                result.IsGranted = false;
                result.Reason = $"Cannot impersonate same or higher level role ({targetHighestRole.RoleName})";
                return result;
            }

            result.IsGranted = true;
            result.Reason = $"Can impersonate {targetHighestRole.RoleName} as {impersonatorHighestRole.RoleName}";
            return result;
        }
    }
}
