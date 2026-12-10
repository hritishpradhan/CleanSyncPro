namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class EmergencyDto
    {
        public int WorkerId { get; set; }
        public string IssueType { get; set; }
        public string Location { get; set; }
    }
}