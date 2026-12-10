namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class ScheduleConflictDto
    {
        public int WorkerId { get; set; }
        public DateTime ShiftStart { get; set; }
        public DateTime ShiftEnd { get; set; }
        public string ConflictReason { get; set; }
    }

}
