using System;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models
{
    public class ScheduledReport
    {
        public int Id { get; set; }
        public string ReportName { get; set; }
        public string Frequency { get; set; }
        public string Recipients { get; set; }
        public DateTime NextRun { get; set; }
        public string Status { get; set; }
    }
}
