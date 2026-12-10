using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        public string RoleName { get; set; }

        // Hierarchical role management
        public string Description { get; set; }
        public int Level { get; set; } // 1=Admin, 2=Supervisor, 3=Worker, 4=Consumer
        public bool CanImpersonate { get; set; } = false;
        public int? ParentRoleId { get; set; } // For role hierarchy

        // Dynamic role assignment fields
        public int? MinTenureDays { get; set; } // Minimum tenure required
        public decimal? MinPerformanceScore { get; set; } // Minimum performance score
        public bool IsAutoAssignable { get; set; } = false; // Can be auto-assigned based on criteria

        // Navigation properties
        public List<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public List<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public Role ParentRole { get; set; }
        public List<Role> ChildRoles { get; set; } = new List<Role>();
    }

    // Junction table for role-permission mapping
    public class RolePermission
    {
        [Key]
        public int RolePermissionId { get; set; }

        public int RoleId { get; set; }
        public int PermissionId { get; set; }

        public Role Role { get; set; }
        public Permission Permission { get; set; }
    }
}
