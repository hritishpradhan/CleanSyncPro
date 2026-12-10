using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class ImpersonationLog
    {
        [Key]
        public int ImpersonationId { get; set; }

        public int ImpersonatorId { get; set; } // Admin doing the impersonation
        public int TargetUserId { get; set; } // User being impersonated
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? EndedAt { get; set; }
        public string Reason { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public bool IsActive => !EndedAt.HasValue;

        [ForeignKey("ImpersonatorId")]
        public User Impersonator { get; set; }

        [ForeignKey("TargetUserId")]
        public User TargetUser { get; set; }
    }
}
