using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models
{
    public class EscalationLog
    {
        [Key]
        public int EscalationId { get; set; }

        public int AlertId { get; set; }
        public string Responder { get; set; }
        public string ActionTaken { get; set; }
        public DateTime ResolvedAt { get; set; }

        [ForeignKey("AlertId")]
        public KpiAlert Alert { get; set; }
    }
}
