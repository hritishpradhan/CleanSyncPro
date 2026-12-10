namespace CleanSyncPro.Backend.Modules.WorkerManagement.Scheduling
{
    public class ConflictResolver
    {
        public bool HasConflict(List<WorkerShift> shifts, DateTime newStart, DateTime newEnd)
        {
            return shifts.Any(shift =>
                newStart < shift.EndTime && newEnd > shift.StartTime);
        }
    }

    public class WorkerShift
    {
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
