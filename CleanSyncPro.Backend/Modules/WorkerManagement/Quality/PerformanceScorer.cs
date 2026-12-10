namespace CleanSyncPro.Backend.Modules.WorkerManagement.Quality
{
    public class PerformanceScorer
    {
        public double CalculateScore(int jobsCompleted, int positiveFeedbackCount, int negativeFeedbackCount)
        {
            double baseScore = jobsCompleted * 10;
            double feedbackScore = (positiveFeedbackCount * 5) - (negativeFeedbackCount * 3);
            double finalScore = baseScore + feedbackScore;

            return Math.Max(0, finalScore); // Ensure non-negative
        }
    }
}
