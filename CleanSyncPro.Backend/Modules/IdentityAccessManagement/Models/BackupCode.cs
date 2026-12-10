using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models
{
    public class BackupCode
    {
        [Key]
        public int CodeId { get; set; }

        public int UserId { get; set; }
        public string Code { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }

}
