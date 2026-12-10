namespace CleanSyncPro.Frontend.Models.IntelligentBooking
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string ServiceType { get; set; }
        public DateTime BookingTime { get; set; }

        public DateTime PreferredDate { get; set; }
        public TimeSpan PreferredTime { get; set; }

        public string Address { get; set; }
        public string Notes { get; set; }

        public string Status { get; set; }

        // ✅ Required for Cancelled Bookings View
        public string Region { get; set; }       // ← Add this
        public string CancellationReason { get; set; } // ← And this

        // Optional (add if you use it in other views)
        public DateTime? ScheduledDateTime { get; set; }
    }
}
