using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class TravelTime
    {
        [Key]
        public int Id { get; set; }

        public int WorkerId { get; set; }

        public string FromLocation { get; set; }
        public double FromLat { get; set; }
        public double FromLng { get; set; }

        public string ToLocation { get; set; }
        public double ToLat { get; set; }
        public double ToLng { get; set; }

        public double EstimatedMinutes { get; set; }

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }

}
