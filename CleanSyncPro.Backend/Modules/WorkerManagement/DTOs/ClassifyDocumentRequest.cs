using Microsoft.AspNetCore.Http;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class ClassifyDocumentRequest
    {
        public int WorkerId { get; set; }
        public string DocumentType { get; set; } // e.g., "ID Proof", "License"
        public IFormFile DocumentFile { get; set; }
        public DateTime UploadedOn { get; set; } = DateTime.UtcNow;

        public IFormFile Document { get; set; }
    }

}
