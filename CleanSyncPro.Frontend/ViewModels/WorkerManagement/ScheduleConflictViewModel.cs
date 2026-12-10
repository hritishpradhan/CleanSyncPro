namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class ScheduleConflictViewModel
    {
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public DateTime ConflictDate { get; set; }
        public string ConflictType { get; set; }
        public string Description { get; set; }
    }
}
