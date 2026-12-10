namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs
{
    public class AnalyticsEventDto
    {
        public int EventId { get; set; }
        public string EventType { get; set; }
        public int UserId { get; set; }
        public string Metadata { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
