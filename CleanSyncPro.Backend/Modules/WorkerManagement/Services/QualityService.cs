namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces
{
    public class QualityService : IQualityService
    {
        public double CalculatePerformanceScore(int jobs, int positive, int negative)
            => jobs * 10 + (positive * 5) - (negative * 3);

        public string EvaluateTier(double score)
        {
            return score switch
            {
                >= 800 => "Gold",
                >= 500 => "Silver",
                >= 250 => "Bronze",
                _ => "Needs Improvement"
            };
        }

        public bool IsCertifiedValid(System.DateTime certDate)
            => certDate.AddMonths(12) >= System.DateTime.UtcNow;
    }

}
