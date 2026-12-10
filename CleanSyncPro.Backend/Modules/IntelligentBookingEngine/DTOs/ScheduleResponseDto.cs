namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class ScheduleResponseDto
    {
        public DateTime ScheduledStartTime { get; set; }
        public DateTime ScheduledEndTime { get; set; }
        public string AssignedResource { get; set; }
        public string SchedulingNotes { get; set; }
    }


}
