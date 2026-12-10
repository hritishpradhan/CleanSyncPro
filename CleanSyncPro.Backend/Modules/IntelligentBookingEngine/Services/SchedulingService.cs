using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Implementations
{
    public class SchedulingService : ISchedulingService
    {
        private readonly AppDbContext _context;

        public SchedulingService(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Real availability-based scheduling
        public async Task<ScheduleResponseDto?> ScheduleJobAsync(ScheduleRequestDto request)
        {
            var preferredStart = request.PreferredStartTime;
            var preferredEnd = preferredStart.AddHours(request.EstimatedDurationInHours);

            var candidate = await _context.ResourceSchedules.FirstOrDefaultAsync(rs =>
                rs.Region == request.Region &&
                rs.ServiceType == request.ServiceType &&
                rs.AvailableFrom <= preferredStart &&
                rs.AvailableTo >= preferredEnd
            );

            if (candidate == null)
                return null; // No available slot → waitlisting will happen in BookingService

            return new ScheduleResponseDto
            {
                ScheduledStartTime = preferredStart,
                ScheduledEndTime = preferredEnd,
                AssignedResource = candidate.ResourceName,
                SchedulingNotes = "Scheduled with real resource."
            };
        }

        // ✅ Return available slots based on filters
        public async Task<IEnumerable<ScheduleResponseDto>> GetAvailableSlotsAsync(ScheduleInputDto input)
        {
            var date = input.Date.Date;

            var schedules = await _context.ResourceSchedules
                .Where(rs =>
                    rs.ServiceType == input.ServiceType &&
                    rs.Region == input.Region &&
                    rs.AvailableFrom.Date == date)
                .ToListAsync();

            return schedules.Select(s => new ScheduleResponseDto
            {
                ScheduledStartTime = s.AvailableFrom,
                ScheduledEndTime = s.AvailableTo,
                AssignedResource = s.ResourceName,
                SchedulingNotes = s.IsOverflowSlot ? "Overflow slot" : "Available"
            });
        }

        // ✅ Waitlist count
        public async Task<int> GetWaitlistCountAsync()
        {
            return await _context.WaitlistEntries.CountAsync();
        }

        // ✅ Scheduled job count
        public async Task<int> GetScheduledJobsCountAsync()
        {
            return await _context.Bookings.CountAsync(b => b.Status == "Scheduled" || b.Status == "Confirmed");
        }

        // ✅ Get all waitlist entries (⏺️ Now includes Id)
        public async Task<List<WaitlistEntryDto>> GetWaitlistAsync()
        {
            return await _context.WaitlistEntries
                .Select(e => new WaitlistEntryDto
                {
                    Id = e.Id, // ✅ Necessary for Promote to work
                    CustomerName = e.CustomerName,
                    ServiceType = e.ServiceType,
                    RequestedDate = e.RequestedDate,
                    PriorityLevel = e.PriorityLevel,
                    AddedTime = e.AddedTime,
                    Status = e.Status
                })
                .ToListAsync();
        }

        // ✅ Get distinct regions
        public async Task<List<string>> GetDistinctRegionsAsync()
        {
            return await _context.ResourceSchedules
                .Select(rs => rs.Region)
                .Where(r => !string.IsNullOrEmpty(r))
                .Distinct()
                .OrderBy(r => r)
                .ToListAsync();
        }

        // ✅ Get distinct service types
        public async Task<List<string>> GetDistinctServiceTypesAsync()
        {
            return await _context.ResourceSchedules
                .Where(r => !string.IsNullOrEmpty(r.ServiceType))
                .Select(r => r.ServiceType)
                .Distinct()
                .ToListAsync();
        }
    }
}
