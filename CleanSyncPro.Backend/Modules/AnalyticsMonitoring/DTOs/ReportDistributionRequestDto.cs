using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs
{
    public class ReportDistributionRequestDto
    {

        public Report Report { get; set; }
        public string Frequency { get; set; }
        public string Recipients { get; set; }
    }
}
