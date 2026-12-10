using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services
{
    public class RuleEngine : IRuleEngine
    {
        public async Task<RuleEvaluationResultDto> EvaluateRulesAsync(BookingRequestDto request)
        {
            var violations = new List<RuleViolationDto>();

            // Example: Check if booking is in the past
            if (request.PreferredDateTime < DateTime.UtcNow)
            {
                violations.Add(new RuleViolationDto
                {
                    RuleId = 101,
                    RuleName = "Booking in the Past",
                    Description = "You cannot schedule a booking in the past.",
                    SuggestedFix = "Select a future date and time.",
                    IsBlocking = true
                });
            }

            // Add more business rule checks here...

            return new RuleEvaluationResultDto
            {
                IsCompliant = violations.All(v => !v.IsBlocking),
                Violations = violations
            };
        }

        public List<RuleViolationDto> CheckCancellationPolicy(int bookingId)
        {
            return new List<RuleViolationDto>
            {
                new RuleViolationDto
                {
                    RuleId = 1,
                    RuleName = "Late Cancellation",
                    Description = "Must cancel 24 hours before the booking time.",
                    SuggestedFix = "Cancel earlier or contact support.",
                    IsBlocking = true
                }
            };
        }
    }
}
