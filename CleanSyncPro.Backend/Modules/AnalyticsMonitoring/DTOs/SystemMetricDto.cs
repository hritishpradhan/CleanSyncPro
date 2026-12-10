namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs
{
    public class SystemMetricDto
    {
        public int MetricId { get; set; }
        public string MetricType { get; set; }
        public decimal Value { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
