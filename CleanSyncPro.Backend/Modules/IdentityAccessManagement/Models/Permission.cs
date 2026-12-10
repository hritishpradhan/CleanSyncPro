using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class Permission
    {
        [Key]
        public int PermissionId { get; set; }

        public string Name { get; set; } // e.g., "READ_USERS", "CREATE_TASKS"
        public string Description { get; set; }
        public string Module { get; set; } // e.g., "IAM", "Tasks", "Dashboard"
        public string ResourceType { get; set; } // e.g., "User", "Task", "Report"
        public string Action { get; set; } // e.g., "READ", "CREATE", "UPDATE", "DELETE"

        // Permission categories for better organization
        public string Category { get; set; } // e.g., "USER_MANAGEMENT", "TASK_MANAGEMENT"
        public int Priority { get; set; } = 0; // For permission hierarchy
        public bool IsSystemPermission { get; set; } = false; // System-level permissions

        // Navigation properties
        public List<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public List<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
    }

    // Direct user permissions (overrides role permissions)
    public class UserPermission
    {
        [Key]
        public int UserPermissionId { get; set; }

        public int UserId { get; set; }
        public int PermissionId { get; set; }
        public bool IsGranted { get; set; } = true; // Can explicitly deny permissions
        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
        public string GrantedBy { get; set; } // Admin who granted the permission
        public DateTime? ExpiresAt { get; set; } // Temporary permissions

        public User User { get; set; }
        public Permission Permission { get; set; }
    }
}
