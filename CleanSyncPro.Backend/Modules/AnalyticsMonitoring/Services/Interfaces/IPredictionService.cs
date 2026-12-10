using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces
{
    public interface IPredictionService
    {
        IEnumerable<PredictionModelDto> GetPredictionModels();

        Task<TopCustomerDto?> GetTopCustomerAsync();

        Task<ChurnCustomerDto?> GetChurnCustomerAsync();

        Task<FutureOrderValueDto> GetFutureOrderValueAsync();
    }
}

