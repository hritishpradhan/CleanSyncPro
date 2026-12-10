using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services
{
    public class WorkerService : IWorkerService
    {
        private readonly AppDbContext _context;

        // Optional: fallback in-memory data
        private readonly Dictionary<int, string> _availability = new();
        private readonly Dictionary<int, decimal> _rates = new();

        public WorkerService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Worker>> GetAllWorkersAsync()
        {
            return await _context.Workers.ToListAsync();
        }

        public string GetAvailability(int workerId)
        {
            return _availability.TryGetValue(workerId, out var avail) ? avail : "Unavailable";
        }

        public void SetAvailability(int workerId, string availability)
        {
            _availability[workerId] = availability;
        }

        public decimal GetHourlyRate(int workerId)
        {
            return _rates.TryGetValue(workerId, out var rate) ? rate : 250;
        }

        // 🗑️ Removed logic using IsAvailable, Region, Skills
        public async Task<List<Worker>> GetAvailableWorkersByRegionAndSkillAsync(string region, string serviceType)
        {
            // Fallback: Just return all workers
            return await _context.Workers.ToListAsync();
        }

        public async Task SetWorkerBusyAsync(int workerId)
        {
            // No IsAvailable in DB anymore — simulate with dictionary
            _availability[workerId] = "Busy";
        }

        public async Task SetWorkerAvailableAsync(int workerId)
        {
            _availability[workerId] = "Available";
        }

        public async Task<Worker?> GetWorkerByIdAsync(int workerId)
        {
            return await _context.Workers.FindAsync(workerId);
        }

        public async Task<bool> UpdateWorkerAsync(Worker worker)
        {
            var existing = await _context.Workers.FindAsync(worker.WorkerId);
            if (existing == null)
            {
                return false;
            }

            existing.Name = worker.Name;
            existing.Email = worker.Email;
            existing.Phone = worker.Phone;
            existing.Tier = worker.Tier;
            existing.SkillSet = worker.SkillSet;
            existing.IsAvailable = worker.IsAvailable;
            existing.CurrentLocation = worker.CurrentLocation;
            existing.EmergencyContact = worker.EmergencyContact;
            existing.DateOfJoining = worker.DateOfJoining;
            existing.LastLogin = worker.LastLogin;

            await _context.SaveChangesAsync();
            _availability[worker.WorkerId] = worker.IsAvailable ? "Available" : "Unavailable";
            return true;
        }
    }
}
