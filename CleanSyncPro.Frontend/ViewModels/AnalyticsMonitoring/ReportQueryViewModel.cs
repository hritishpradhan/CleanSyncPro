using System;

namespace CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring
{
    public class ReportQueryViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string ServiceType { get; set; }
        public string Region { get; set; }
    }
}
