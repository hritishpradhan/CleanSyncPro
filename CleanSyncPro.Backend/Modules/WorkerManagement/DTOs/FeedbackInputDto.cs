namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class FeedbackInputDto
    {
        public int WorkerId { get; set; }

        public int CustomerId { get; set; }

        public string FeedbackText { get; set; }

        public int Rating { get; set; } // 1 to 5 scale
    }
}
