using System;

namespace CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring
{
    public class EscalationLogViewModel
    {
        public string TicketId { get; set; }
        public string EscalatedBy { get; set; }
        public DateTime EscalatedAt { get; set; }
        public string IssueSummary { get; set; }
        public string CurrentStatus { get; set; }
    }
}
