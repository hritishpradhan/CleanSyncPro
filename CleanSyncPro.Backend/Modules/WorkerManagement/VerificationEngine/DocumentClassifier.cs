namespace CleanSyncPro.Backend.Modules.WorkerManagement.VerificationEngine
{
    public class DocumentClassifier
    {
        public string ClassifyDocument(string filePath)
        {
            // Simulating document classification logic
            if (filePath.Contains("ID"))
                return "Identification Document";
            else if (filePath.Contains("Certification"))
                return "Certification Document";
            else
                return "Unknown Document Type";
        }
    }
}
