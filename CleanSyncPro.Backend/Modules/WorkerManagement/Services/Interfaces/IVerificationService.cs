namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces
{
    public interface IVerificationService
    {
        string ExtractTextFromImage(byte[] fileBytes);
        bool IsFraudulent(string text);
        string ClassifyDocument(string fileName);
        bool VerifySignature(byte[] fileBytes);
    }
}
