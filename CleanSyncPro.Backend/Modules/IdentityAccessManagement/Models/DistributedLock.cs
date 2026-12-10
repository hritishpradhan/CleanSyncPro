using System;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class DistributedLock
    {
        [Key]
        public int LockId { get; set; }

        public string LockName { get; set; } // e.g., "USER_ROLE_UPDATE", "PASSWORD_RESET"
        public string ResourceId { get; set; } // e.g., UserId, SessionId
        public string OwnerId { get; set; } // Instance/Process that owns the lock
        public DateTime AcquiredAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public string Operation { get; set; } // Description of the operation being locked

        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    }
}
