using System;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class ScheduleRequestDto
    {
        public int BookingId { get; set; }
        public DateTime PreferredStartTime { get; set; }
        public int EstimatedDurationInHours { get; set; }
        public string ServiceType { get; set; }
        public string Region { get; set; }
    }

}
