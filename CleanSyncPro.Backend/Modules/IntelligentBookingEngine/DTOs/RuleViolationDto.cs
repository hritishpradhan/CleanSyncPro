namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class RuleViolationDto
    {
        public int? RuleId { get; set; } // Optional
        public string RuleName { get; set; }
        public string Description { get; set; }
        public string SuggestedFix { get; set; } // Optional
        public bool IsBlocking { get; set; } // For EvaluateRulesAsync
    }
}
