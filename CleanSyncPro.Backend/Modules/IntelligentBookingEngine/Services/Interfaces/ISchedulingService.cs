using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces
{
    public interface ISchedulingService
    {
        Task<ScheduleResponseDto> ScheduleJobAsync(ScheduleRequestDto request);
        Task<IEnumerable<ScheduleResponseDto>> GetAvailableSlotsAsync(ScheduleInputDto input);
        Task<int> GetWaitlistCountAsync();
        Task<int> GetScheduledJobsCountAsync();
        Task<List<WaitlistEntryDto>> GetWaitlistAsync(); // New method
        Task<List<string>> GetDistinctRegionsAsync();
        Task<List<string>> GetDistinctServiceTypesAsync();

    }
}
