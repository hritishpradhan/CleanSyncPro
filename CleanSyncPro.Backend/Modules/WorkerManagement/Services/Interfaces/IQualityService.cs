namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces
{
    public interface IQualityService
    {
        double CalculatePerformanceScore(int jobs, int positive, int negative);
        string EvaluateTier(double score);
        bool IsCertifiedValid(System.DateTime certDate);
    }

}
