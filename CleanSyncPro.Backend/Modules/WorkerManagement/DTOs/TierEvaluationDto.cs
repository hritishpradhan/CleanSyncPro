namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class TierEvaluationDto
    {
        public int WorkerId { get; set; }
        public string CurrentTier { get; set; }
        public string RecommendedTier { get; set; }
        public string Reason { get; set; }
    }

}
