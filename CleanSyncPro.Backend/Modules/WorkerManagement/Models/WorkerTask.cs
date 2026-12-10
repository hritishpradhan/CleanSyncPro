using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class WorkerTask
    {
        [Key]
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public string TaskName { get; set; }
        public bool IsCompleted { get; set; }
        public int TimeTakenMinutes { get; set; }

        [ForeignKey("WorkerId")]
        public Worker? Worker { get; set; }
    }

}
