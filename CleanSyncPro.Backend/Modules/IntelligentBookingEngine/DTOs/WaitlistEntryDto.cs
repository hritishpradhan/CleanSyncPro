namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class WaitlistEntryDto
    {
        public int Id { get; set; } // ✅ Required for Promote operation

        public string CustomerName { get; set; }
        public string ServiceType { get; set; }
        public DateTime RequestedDate { get; set; }
        public string PriorityLevel { get; set; }
        public DateTime AddedTime { get; set; }
        public string Status { get; set; }
    }
}
