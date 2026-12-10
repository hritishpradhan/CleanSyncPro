using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces
{
    public interface IPricingService
    {
        Task<PriceResponseDto> CalculatePriceAsync(PriceQueryDto dto); // ✅ Correct return type
        Task<decimal> CalculateEstimatedPrice(string serviceType, DateTime preferredDateTime); // (optional for BookingService)
    }
}



