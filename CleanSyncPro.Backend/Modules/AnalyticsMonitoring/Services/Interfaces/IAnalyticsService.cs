using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces
{
    public interface IAnalyticsService
    {
        IEnumerable<AnalyticsEventDto> GetAllEvents();
        IEnumerable<KpiAlert> GetActiveKpiAlerts();
        Task<object> GetWorkerJobAcceptanceRateAsync();
        Task<IEnumerable<WorkerDemandForecastDto>> GetWorkerDemandForecastAsync();
    }
}
