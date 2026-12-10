namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class PerformanceViewModel
    {
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public DateTime EvaluationDate { get; set; }
        public double QualityScore { get; set; }
        public double TimelinessScore { get; set; }
        public double CustomerSatisfactionScore { get; set; }
        public string Comments { get; set; }

        public double TotalScore => Math.Round((QualityScore + TimelinessScore + CustomerSatisfactionScore) / 3, 2);
    }
}
