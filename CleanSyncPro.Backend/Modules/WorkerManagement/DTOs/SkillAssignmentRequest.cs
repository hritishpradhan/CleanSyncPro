using Microsoft.AspNetCore.Http;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class SkillAssignmentRequest
    {
        public int WorkerId { get; set; }
        public int TaskId { get; set; }
        public List<string> RequiredSkills { get; set; }
    }

}
