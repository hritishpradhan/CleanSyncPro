using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class PasswordHistory
    {
        [Key]
        public int PasswordHistoryId { get; set; }

        public int UserId { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsBreached { get; set; } = false; // Marked if found in breach database
        public DateTime? BreachDetectedAt { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
