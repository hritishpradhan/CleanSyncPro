namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class ConflictResolutionRequest
    {
        public int WorkerId { get; set; }
        public DateTime ShiftStartTime { get; set; }
        public DateTime ShiftEndTime { get; set; }
    }
}
