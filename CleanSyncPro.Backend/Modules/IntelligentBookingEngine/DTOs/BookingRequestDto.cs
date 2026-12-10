namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class BookingRequestDto
    {
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string ServiceType { get; set; }
        public DateTime PreferredDateTime { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }

        public int UserId { get; set; }

        // Calculated/optional fields
        public decimal? EstimatedPrice { get; set; }
        public decimal? FinalPrice { get; set; }
        public string? Status { get; set; }

        // ✅ NEW: Waitlist Support
        public bool IsWaitlisted { get; set; } = false; // default false

        public string? PriorityLevel { get; set; } // Optional: Low, Medium, High
        public DateTime? RequestedDate { get; set; } // Optional: fallback when preferred date fails
    }
}
