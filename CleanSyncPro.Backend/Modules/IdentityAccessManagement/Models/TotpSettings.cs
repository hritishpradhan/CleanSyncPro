using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class TotpSettings
    {
        [Key]
        public int TotpId { get; set; }

        public int UserId { get; set; }
        public string SecretKey { get; set; }
        public bool IsEnabled { get; set; }
        public DateTime CreatedAt { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}