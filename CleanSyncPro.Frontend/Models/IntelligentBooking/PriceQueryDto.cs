using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Frontend.Models.IntelligentBooking
{
    public class PriceQueryDto
    {
        [Required]
        public string ServiceType { get; set; }

        [Required]
        public string Region { get; set; }

        public bool IsLoyalCustomer { get; set; }
        public bool IsEnterpriseClient { get; set; }
    }
}
