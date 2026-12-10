using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class Session
    {
        [Key]
        public int SessionId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string Token { get; set; }

        [Required]
        public DateTime ExpiresAt { get; set; }

        // Essential fields for production-grade token management
        public bool IsRevoked { get; set; } = false;  // For logout and security revocation
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;  // For session tracking and auditing


        // Enhanced fields for session security
        public string DeviceFingerprint { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public DateTime LastActivity { get; set; } = DateTime.UtcNow;


        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
