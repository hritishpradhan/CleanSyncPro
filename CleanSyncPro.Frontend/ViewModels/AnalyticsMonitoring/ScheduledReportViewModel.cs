using System;

namespace CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring.Reporting
{
    public class ScheduledReportViewModel
    {
        public int Id { get; set; }
        public string ReportName { get; set; }
        public string Frequency { get; set; }  // Daily, Weekly, etc.
        public string Recipients { get; set; } // comma-separated emails
        public DateTime NextRun { get; set; }
        public string Status { get; set; }
    }
}
