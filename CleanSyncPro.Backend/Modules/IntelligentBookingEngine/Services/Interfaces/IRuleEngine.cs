using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces
{
    public interface IRuleEngine
    {
        Task<RuleEvaluationResultDto> EvaluateRulesAsync(BookingRequestDto request);
    }
}
