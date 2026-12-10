using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.Payments.Models
{
    public class FinancialReport
    {
        [Key]
        public int ReportId { get; set; }

        public string GeneratedBy { get; set; }
        public string ReportType { get; set; }
        public DateTime ReportDate { get; set; }
        public string FileUrl { get; set; }
    }
}
