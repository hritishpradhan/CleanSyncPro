//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
//{
//    public class QualityAssurance
//    {
//        [Key]
//        public int QAId { get; set; }

//        public int WorkerId { get; set; }
//        public decimal Score { get; set; }

//        [ForeignKey("WorkerId")]
//        public Worker Worker { get; set; }
//    }

//}


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class QualityAssurance
    {
        [Key]
        public int QAId { get; set; }

        public int WorkerId { get; set; }

        // Multi-factor performance scoring
        public decimal Score { get; set; }
        public decimal TimelinessScore { get; set; }
        public decimal AccuracyScore { get; set; }
        public decimal CustomerFeedbackScore { get; set; }
        public DateTime EvaluatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }

}
