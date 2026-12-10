namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces
{
    public class VerificationService : IVerificationService
    {
        public string ExtractTextFromImage(byte[] fileBytes)
        {
            return "[SIMULATED OCR] This is dummy text from image.";
        }

        public bool IsFraudulent(string text)
        {
            return text.Contains("fake") || text.Contains("1234");
        }

        public string ClassifyDocument(string fileName)
        {
            if (fileName.Contains("ID")) return "ID Card";
            if (fileName.Contains("Cert")) return "Certificate";
            return "Unknown";
        }

        public bool VerifySignature(byte[] fileBytes)
        {
            return fileBytes.Length % 2 == 0; // Mock: even length = valid
        }
    }
}
