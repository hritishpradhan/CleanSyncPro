using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models
{
    public class JobAssignment
    {
        public int Id { get; set; }
        [ForeignKey("BookingId")]

        public int BookingId { get; set; }
        public Booking Booking { get; set; }

        public string AssignedWorker { get; set; }

        public DateTime ScheduledStartTime { get; set; }
        public DateTime ScheduledEndTime { get; set; }

        public string RouteDetails { get; set; } // Optimized job chaining info
        
    }

}
