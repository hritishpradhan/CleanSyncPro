namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs
{
    public class PredictionModelDto
    {
        public int ModelId { get; set; }
        public string Type { get; set; }
        public double Accuracy { get; set; }
        public DateTime TrainedAt { get; set; }
    }
}
