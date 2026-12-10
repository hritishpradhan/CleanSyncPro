using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces
{
    public interface IWorkerAvailabilityService
    {
        Task<IEnumerable<ResourceScheduleDTO>> GetAvailabilityAsync(int workerId);

        Task<ResourceScheduleDTO?> GetAvailabilityByIdAsync(int id, int workerId);

    }
}
