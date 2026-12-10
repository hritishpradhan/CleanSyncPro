using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class Notification
    {
        [Key]
        public int WorkerId { get; set; }
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }
}
