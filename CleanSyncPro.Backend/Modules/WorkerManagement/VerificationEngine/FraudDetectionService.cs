using System.Text.RegularExpressions;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.VerificationEngine
{
    public class FraudDetectionService
    {
        public bool IsFraudulent(string extractedText)
        {
            // Simple regex check for fake IDs or patterns (this is an example, adapt as needed)
            var suspiciousPatterns = new[]
            {
                @"\b(?:1234|0000|1111)\d{4}\b",  // Example pattern for fake IDs
                @"\b(?:fake|scam|fraud)\b"        // Example keywords for fraudulent terms
            };

            foreach (var pattern in suspiciousPatterns)
            {
                if (Regex.IsMatch(extractedText, pattern, RegexOptions.IgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
