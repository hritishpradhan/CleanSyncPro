using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services
{
    public class WorkerAvailabilityService : IWorkerAvailabilityService
    {
        private readonly AppDbContext _context;

        public WorkerAvailabilityService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ResourceScheduleDTO>> GetAvailabilityAsync(int workerId)
        {
            return await _context.ResourceSchedules
                .Where(r => r.WorkerId == workerId)
                .Select(r => new ResourceScheduleDTO
                {
                    Id = r.Id,
                    WorkerId = r.WorkerId,
                    ResourceName = r.ResourceName,
                    AvailableFrom = r.AvailableFrom,
                    AvailableTo = r.AvailableTo,
                    IsOverflowSlot = r.IsOverflowSlot,
                    Region = r.Region,
                    ServiceType = r.ServiceType
                })
                .ToListAsync();
        }

        public async Task<ResourceScheduleDTO?> GetAvailabilityByIdAsync(int id, int workerId)
        {
            var schedule = await _context.ResourceSchedules
                .FirstOrDefaultAsync(r => r.Id == id && r.WorkerId == workerId);

            if (schedule == null) return null;

            return new ResourceScheduleDTO
            {
                Id = schedule.Id,
                WorkerId = schedule.WorkerId,
                ResourceName = schedule.ResourceName,
                AvailableFrom = schedule.AvailableFrom,
                AvailableTo = schedule.AvailableTo,
                IsOverflowSlot = schedule.IsOverflowSlot,
                Region = schedule.Region,
                ServiceType = schedule.ServiceType
            };
        }
    }
}
