using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class SecurityAlert
    {
        [Key]
        public int SecurityAlertId { get; set; }

        public int UserId { get; set; }
        public string AlertType { get; set; } // "CONCURRENT_SESSIONS", "SUSPICIOUS_LOCATION", "VELOCITY_EXCEEDED"
        public string Description { get; set; }
        public string IpAddress { get; set; }
        public string Location { get; set; }
        public bool IsResolved { get; set; } = false;
        public DateTime AlertTime { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
