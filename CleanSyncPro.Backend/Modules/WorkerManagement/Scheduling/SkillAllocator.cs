namespace CleanSyncPro.Backend.Modules.WorkerManagement.Scheduling
{
    public class SkillAllocator
    {
        public int? AllocateWorkerBasedOnSkills(List<WorkerSkillProfile> workers, List<string> requiredSkills)
        {
            foreach (var worker in workers)
            {
                if (requiredSkills.All(skill => worker.Skills.Contains(skill)))
                {
                    return worker.WorkerId;
                }
            }

            return null; // No suitable match
        }
    }

    public class WorkerSkillProfile
    {
        public int WorkerId { get; set; }
        public List<string> Skills { get; set; } = new();
    }
}
