using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services
{
    public class PricingService : IPricingService
    {
        public Task<PriceResponseDto> CalculatePriceAsync(PriceQueryDto dto)
        {
            var basePrice = 100m;
            var surge = dto.TimeSlot.Hour >= 18 ? 1.5m : 1.0m;
            var loyaltyDiscount = dto.IsLoyalCustomer ? 10 : 0;
            var contractDiscount = dto.IsEnterpriseClient ? 15 : 0;

            var final = basePrice * surge - (loyaltyDiscount + contractDiscount);

            return Task.FromResult(new PriceResponseDto
            {
                BasePrice = basePrice,
                SurgeMultiplier = surge,
                FinalPrice = final,
                PricingDetails = "Calculated with surge + discounts"
            });
        }

        public Task<decimal> CalculateEstimatedPrice(string serviceType, DateTime preferredDateTime)
        {
            var basePrice = serviceType switch
            {
                "Cleaning" => 120m,
                "Maintenance" => 150m,
                "Repair" => 200m,
                _ => 100m
            };

            if (preferredDateTime.Hour >= 18)
                basePrice *= 1.2m;

            return Task.FromResult(basePrice);
        }
    }
}
