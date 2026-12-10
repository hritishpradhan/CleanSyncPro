using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces
{
    public interface IJobAssignmentService
    {
        Task<List<JobAssignmentDto>> GetAllJobAssignmentsAsync();
    }
}
