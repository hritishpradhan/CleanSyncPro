namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    // File: DTOs/BookingDto.cs
    public class BookingDto
    {
        public int Id { get; set; }

        public string CustomerName { get; set; }

        public string Email { get; set; }

        public string ServiceType { get; set; }

        public DateTime PreferredDateTime { get; set; }

        public DateTime? ScheduledDateTime { get; set; }

        public string Address { get; set; }

        public decimal EstimatedPrice { get; set; }

        public decimal FinalPrice { get; set; }

        public string Status { get; set; }

        public string Notes { get; set; }

        public int UserId { get; set; }

        // ✅ NEW: Region (treated as Address field if mapped from frontend)
        public string Region { get; set; }
    }
}
