using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models
{
    public class WaitlistEntry
    {
        public int Id { get; set; }

        public string CustomerName { get; set; }

        public string ServiceType { get; set; }

        public DateTime RequestedDate { get; set; }

        public string PriorityLevel { get; set; } // Low, Medium, High

        public DateTime AddedTime { get; set; }

        public string Status { get; set; } // Waiting, Promoted, Expired

        // ✅ Nullable BookingId (used when promoted and linked to a booking)
        public int? BookingId { get; set; }

        // ✅ Navigation property to Booking (optional, but used in promotion logic)
        [ForeignKey("BookingId")]
        public virtual Booking? Booking { get; set; }
    }
}
