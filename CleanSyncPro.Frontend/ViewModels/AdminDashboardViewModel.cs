using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
namespace CleanSyncPro.Frontend.ViewModels
{
    public class AdminDashboardViewModel
    {
        public List<KpiAlert> KpiAlerts { get; set; }
        public List<SystemMetric> SystemMetrics { get; set; }
    }
}
