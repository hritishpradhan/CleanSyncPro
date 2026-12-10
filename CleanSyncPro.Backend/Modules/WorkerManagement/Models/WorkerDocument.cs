//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
//{
//    public class WorkerDocument
//    {
//        [Key]
//        public int DocumentId { get; set; }

//        public int WorkerId { get; set; }
//        public string Type { get; set; }
//        public string FilePath { get; set; }

//        [ForeignKey("WorkerId")]
//        public Worker Worker { get; set; }
//    }

//}


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class WorkerDocument
    {
        [Key]
        public int DocumentId { get; set; }

        public int WorkerId { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        [MaxLength(255)]
        public string FilePath { get; set; }

        // Document verification pipeline fields
        public string? Classification { get; set; }
        public bool IsValidated { get; set; }
        public string? OcrData { get; set; }
        public string? MetadataJson { get; set; }
        public string? DigitalSignature { get; set; }
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }

}
