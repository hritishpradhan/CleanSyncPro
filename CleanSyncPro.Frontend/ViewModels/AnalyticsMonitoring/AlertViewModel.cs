namespace CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring
{
    public class AlertViewModel
    {
        public int AlertId { get; set; }
        public string MetricName { get; set; }
        public string Severity { get; set; }  // e.g., Info, Warning, Critical
        public string Message { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
