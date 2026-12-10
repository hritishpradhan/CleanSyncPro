// File: Modules/IntelligentBookingEngine/Models/Booking.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public string ServiceType { get; set; }
        public DateTime PreferredDateTime { get; set; }
        public DateTime? ScheduledDateTime { get; set; }
        public string Address { get; set; }
        public string Notes { get; set; }
        public decimal EstimatedPrice { get; set; }
        public decimal FinalPrice { get; set; }
        public string Status { get; set; }

        // ✅ Add this
        public int UserId { get; set; }
        public virtual ICollection<AnalyticsEvent> AnalyticsEvents { get; set; }


    }
}
