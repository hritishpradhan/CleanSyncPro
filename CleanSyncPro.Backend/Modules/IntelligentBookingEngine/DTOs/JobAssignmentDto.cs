using System;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class JobAssignmentDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public string CustomerName { get; set; }
        public string ServiceType { get; set; }
        public string AssignedWorker { get; set; }
        public DateTime ScheduledStartTime { get; set; }
        public DateTime ScheduledEndTime { get; set; }
        public string RouteDetails { get; set; }
    }
}
