using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class Feedback
    {
        [Key]
        public int Id { get; set; }

        public int WorkerId { get; set; }
        public int? UserId { get; set; }

        public string CustomerName { get; set; }
        public int Rating { get; set; }  // 1 to 5
        public string Comments { get; set; }

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}
