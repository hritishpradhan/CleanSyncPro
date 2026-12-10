using System;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class ScheduleInputDto
    {
        public string ServiceType { get; set; }
        public DateTime Date { get; set; }
        public string Region { get; set; }
    }


}
