using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models
{
    public class SystemMetric
    {
        [Key]
        public int MetricId { get; set; }

        public string MetricType { get; set; }
        public decimal Value { get; set; }
        public DateTime Timestamp { get; set; }
        public string Source { get; set; }
    }
}
