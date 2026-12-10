using System;

namespace CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring
{
    public class ReportViewModel
    {
        public string ReportName { get; set; }
        public DateTime GeneratedDate { get; set; }
        public string GeneratedBy { get; set; }
        public string FilePath { get; set; }
        public string DownloadUrl { get; set; }
    }
}
