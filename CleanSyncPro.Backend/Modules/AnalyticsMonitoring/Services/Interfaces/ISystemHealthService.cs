//using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
//using System.Collections.Generic;

//namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces
//{
//    public interface ISystemHealthService
//    {
//        IEnumerable<SystemMetricDto> GetMetrics();

//        long GetBackendResponseTime();

//        int GetWorkersNeededThisMonth();

//        string GetSlaAlert();
//    }
//}

using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces
{
    public interface ISystemHealthService
    {
        IEnumerable<SystemMetricDto> GetMetrics();
        long GetBackendResponseTime();
        int GetWorkersNeededThisMonth();
        string GetSlaAlert();
    }
}
