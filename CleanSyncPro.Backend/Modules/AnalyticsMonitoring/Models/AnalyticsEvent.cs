using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models
{
    public class AnalyticsEvent
    {
        [Key]
        public int EventId { get; set; }

        public string EventType { get; set; }
        public int UserId { get; set; }

        public int? BookingId { get; set; }  // Nullable FK to Booking

        public string Metadata { get; set; }
        public DateTime Timestamp { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("BookingId")]
        public Booking Booking { get; set; }
    }
}
