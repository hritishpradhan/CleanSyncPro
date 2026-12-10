namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class CertificationsDto
    {
        public int WorkerId { get; set; }
        public string CertificateName { get; set; }
        public string IssuingAuthority { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }      
}
