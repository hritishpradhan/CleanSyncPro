//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
//{
//    public class WorkerVerification
//    {
//        [Key]
//        public int VerificationId { get; set; }

//        public int WorkerId { get; set; }
//        public string Status { get; set; }

//        [ForeignKey("WorkerId")]
//        public Worker Worker { get; set; }
//    }

//}


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class WorkerVerification
    {
        [Key]
        public int VerificationId { get; set; }

        public int WorkerId { get; set; }
        public int DocumentId { get; set; }

        [Required]
        public string VerificationType { get; set; } // OCR, Metadata, Signature
        public string Status { get; set; }
        public DateTime VerifiedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }

        [ForeignKey("DocumentId")]
        public WorkerDocument Document { get; set; }
    }

}
