namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class FeedbackDto
    {
        public int WorkerId { get; set; }
        public string CustomerName { get; set; }
        public int Rating { get; set; }  // 1 to 5
        public string Comments { get; set; }
    }

}
