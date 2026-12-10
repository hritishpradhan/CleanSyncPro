using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class AuditLog
    {
        [Key]
        public int LogId { get; set; }

        public int UserId { get; set; }
        public string Action { get; set; }
        public DateTime Timestamp { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }

}
