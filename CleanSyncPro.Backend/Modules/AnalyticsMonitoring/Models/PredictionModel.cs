using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models
{
    public class PredictionModel
    {
        [Key]
        public int ModelId { get; set; }

        public string Type { get; set; }
        public string Description { get; set; }
        public double Accuracy { get; set; }
        public DateTime TrainedAt { get; set; }
    }
}
