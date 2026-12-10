using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class TravelTimeViewModel
    {
        [Key]
        public int WorkerId { get; set; }
        public string FromLocation { get; set; }
        public string ToLocation { get; set; }
        public double EstimatedMinutes { get; set; }

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }
}
