using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models
{
    public class DynamicPricing
    {
        public int Id { get; set; }

        public string ServiceType { get; set; }
        public DateTime Timestamp { get; set; }

        public decimal BasePrice { get; set; }
        public decimal SurgeMultiplier { get; set; }
        public decimal LoyaltyDiscount { get; set; }
        public decimal ContractAdjustment { get; set; }

        public decimal FinalPrice => (BasePrice * SurgeMultiplier) - LoyaltyDiscount + ContractAdjustment;
    }

}
