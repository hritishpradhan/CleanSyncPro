namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs
{
    public class RuleEvaluationResultDto
    {
        public bool IsCompliant { get; set; }
        public List<RuleViolationDto> Violations { get; set; }
    }

}
