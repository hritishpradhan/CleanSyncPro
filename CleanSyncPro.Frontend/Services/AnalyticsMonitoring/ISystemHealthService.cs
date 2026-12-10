using System.Threading.Tasks;

namespace CleanSyncPro.Frontend.Services.AnalyticsMonitoring
{
    public interface ISystemHealthService
    {
        Task<long> GetBackendResponseTimeAsync();
        Task<int> GetWorkersNeededThisMonthAsync();
    }
}
