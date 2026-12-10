using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class Certifications
    {
        [Key]
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public string CertificateName { get; set; }
        public string IssuingAuthority { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }

}
