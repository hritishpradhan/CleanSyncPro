namespace CleanSyncPro.Backend.Modules.WorkerManagement.Quality
{
    public class ComplianceTracker
    {
        public bool IsCertificationValid(DateTime certificationDate, int validMonths = 12)
        {
            var expiryDate = certificationDate.AddMonths(validMonths);
            return DateTime.UtcNow <= expiryDate;
        }

        public int DaysUntilExpiry(DateTime certificationDate, int validMonths = 12)
        {
            var expiry = certificationDate.AddMonths(validMonths);
            return (expiry - DateTime.UtcNow).Days;
        }
    }
}
