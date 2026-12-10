using CleanSyncPro.Backend.Modules.WorkerManagement.Models;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces
{
    public interface IWorkerService
    {
        string GetAvailability(int workerId);
        void SetAvailability(int workerId, string availability);
        decimal GetHourlyRate(int workerId);
        Task<List<Worker>> GetAvailableWorkersByRegionAndSkillAsync(string region, string serviceType);
        Task SetWorkerBusyAsync(int workerId);
        Task SetWorkerAvailableAsync(int workerId);
        Task<Worker?> GetWorkerByIdAsync(int workerId);
        Task<bool> UpdateWorkerAsync(Worker worker);

        Task<List<Worker>> GetAllWorkersAsync();

    }
}
