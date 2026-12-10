using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class Performance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("WorkerId")]
        public int WorkerId { get; set; }

        public DateTime EvaluationDate { get; set; } = DateTime.UtcNow;

        [Range(0, 10)]
        public double QualityScore { get; set; }

        [Range(0, 10)]
        public double TimelinessScore { get; set; }

        [Range(0, 10)]
        public double CustomerSatisfactionScore { get; set; }

        public string Comments { get; set; }

        // Navigation property
        public Worker Worker { get; set; }
    }
}
