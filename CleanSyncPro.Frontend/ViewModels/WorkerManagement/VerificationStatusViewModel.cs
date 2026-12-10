namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class VerificationStatusViewModel
    {
        public IFormFile OcrDocument { get; set; }
        public string OcrResult { get; set; }

        public IFormFile SignatureDocument { get; set; }
        public string SignatureStatus { get; set; }

        public IFormFile ClassificationDocument { get; set; }
        public string ClassificationResult { get; set; }

        public string Metadata { get; set; }
        public string MetadataStatus { get; set; }
    }
}
