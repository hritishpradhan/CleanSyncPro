namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class PriceResponseDto
    {
        public decimal BasePrice { get; set; }
        public decimal SurgeMultiplier { get; set; }
        public decimal LoyaltyDiscount { get; set; }
        public decimal ContractPriceAdjustment { get; set; }
        public decimal FinalPrice { get; set; }
        public string PricingDetails { get; set; }
    }

}
