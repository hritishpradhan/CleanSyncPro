using System;

namespace CleanSyncPro.Frontend.ViewModels.Dashboard
{
    public class UserDashboardViewModel
    {
        public DateTime? ScheduledStartTime { get; set; }
        public DateTime? ScheduledEndTime { get; set; }
        public string AssignedResource { get; set; } = string.Empty;
        public string SchedulingNotes { get; set; } = string.Empty;

        // Optional: Convenience flag for view logic
        public bool HasSlotInfo => ScheduledStartTime.HasValue && ScheduledEndTime.HasValue && !string.IsNullOrEmpty(AssignedResource);
    }
}
