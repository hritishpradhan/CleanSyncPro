namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class VerificationStatusDto
    {
        public int WorkerId { get; set; }

        public string Status { get; set; } // e.g., "Verified", "Pending", "Rejected"
        public string VerificationType { get; set; } // e.g., OCR, Metadata, Signature, Classification
        public IFormFile? Document { get; set; }
        public string? MetadataJson { get; set; }    // Optional for ValidateMetadata
        public string? Result { get; set; }

        public IFormFile OcrDocument { get; set; }
        public IFormFile SignatureDocument { get; set; }
        public IFormFile ClassificationDocument { get; set; }// OCR text, Signature result, Classification, etc.
    }
}
