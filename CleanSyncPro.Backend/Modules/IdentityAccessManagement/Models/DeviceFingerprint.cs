using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class DeviceFingerprint
    {
        [Key]
        public int DeviceId { get; set; }

        public int UserId { get; set; }
        public string Fingerprint { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }

}
