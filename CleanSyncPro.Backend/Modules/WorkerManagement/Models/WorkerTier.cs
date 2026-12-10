using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class WorkerTier
    {
        [Key]
        public int WorkerId { get; set; }
        public string CurrentTier { get; set; }
        public string RecommendedTier { get; set; }
        public string Reason { get; set; }

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }

}
