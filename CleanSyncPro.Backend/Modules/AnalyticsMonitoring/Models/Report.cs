using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models
{
    public class Report
    {
        [Key]
        public int ReportId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Format { get; set; } // e.g. PDF, Excel
        public DateTime CreatedAt { get; set; }
        public string FilePath { get; set; }
    }
}
