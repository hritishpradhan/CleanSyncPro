namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs
{
    public class ReportQueryDto
    {
        public string ReportName { get; set; }
        public string Format { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
