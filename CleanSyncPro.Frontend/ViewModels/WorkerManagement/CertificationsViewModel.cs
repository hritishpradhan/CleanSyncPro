using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class CertificationsViewModel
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

        public List<Certifications> Certificates { get; set; } = new();
        public Certifications NewCertificate { get; set; } = new();
    }
}
