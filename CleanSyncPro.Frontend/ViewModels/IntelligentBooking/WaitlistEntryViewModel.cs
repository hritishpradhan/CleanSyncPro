using System;

namespace CleanSyncPro.Frontend.ViewModels.IntelligentBooking
{
    public class WaitlistEntryViewModel
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; }
        public string PriorityLevel { get; set; } = "Medium";
        public DateTime AddedTime { get; set; }
        public string Status { get; set; } = "Waiting";
    }
}
