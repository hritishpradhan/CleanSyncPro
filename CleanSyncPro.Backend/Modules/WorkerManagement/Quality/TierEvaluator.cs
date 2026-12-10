namespace CleanSyncPro.Backend.Modules.WorkerManagement.Quality
{
    public class TierEvaluator
    {
        public string EvaluateTier(double score)
        {
            if (score >= 800)
                return "Gold";
            else if (score >= 500)
                return "Silver";
            else if (score >= 250)
                return "Bronze";
            else
                return "Needs Improvement";
        }
    }
}
