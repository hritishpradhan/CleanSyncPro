using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class LoginAttempt
    {
        [Key]
        public int LoginAttemptId { get; set; }

        public int? UserId { get; set; } // Nullable for failed attempts
        public string Email { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public bool IsSuccessful { get; set; }
        public string FailureReason { get; set; }
        public DateTime AttemptTime { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
