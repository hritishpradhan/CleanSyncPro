using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models
{
    public class CustomerSegmentation
    {
        [Key]
        public int SegmentId { get; set; }

        public string SegmentName { get; set; }
        public string Criteria { get; set; }
        public string ColorCode { get; set; } // Optional: For dashboard UI
    }
}
