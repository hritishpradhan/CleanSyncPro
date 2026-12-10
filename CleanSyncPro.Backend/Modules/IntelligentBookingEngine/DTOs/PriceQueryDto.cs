namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class PriceQueryDto
    {
        public DateTime TimeSlot { get; set; }           // For surge pricing
        public bool IsLoyalCustomer { get; set; }        // For loyalty discount
        public bool IsEnterpriseClient { get; set; }     // For contract pricing
        public string ServiceType { get; set; }          // Optional: for service-based pricing
        public string Region { get; set; }               // Optional: for region-specific pricing
    }
}
