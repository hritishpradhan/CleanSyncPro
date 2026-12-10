using System;

namespace CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring
{
    public class AnalyticsEventViewModel
    {
        public string EventType { get; set; }
        public string Description { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserOrSystem { get; set; }
    }
}
