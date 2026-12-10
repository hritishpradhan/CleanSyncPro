namespace CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring
{
    public class SystemHealthViewModel
    {
        public long BackendResponseTime { get; set; }
        public int WorkersNeeded { get; set; }
        public string SlaMessage { get; set; }
    }
}
