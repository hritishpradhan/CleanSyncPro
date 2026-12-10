using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models
{
    public class KpiAlert
    {
        [Key]
        public int AlertId { get; set; }

        public string KpiName { get; set; }
        public decimal Threshold { get; set; }
        public DateTime TriggeredAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string Severity { get; set; }
        public string Details { get; set; }
    }
}
