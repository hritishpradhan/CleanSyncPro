using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class OtpToken
    {
        [Key]
        public int OtpId { get; set; }

        public int UserId { get; set; }
        public string Code { get; set; }
        public DateTime ExpiresAt { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }

}
