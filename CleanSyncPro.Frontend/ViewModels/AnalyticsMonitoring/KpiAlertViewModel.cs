using System;

namespace CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring
{
    public class KpiAlertViewModel
    {
        public string KpiName { get; set; }
        public string Threshold { get; set; }      // <-- string here, causes conversion error
        public DateTime TriggeredAt { get; set; }
        public string Severity { get; set; }
        public string Details { get; set; }
    }
}
