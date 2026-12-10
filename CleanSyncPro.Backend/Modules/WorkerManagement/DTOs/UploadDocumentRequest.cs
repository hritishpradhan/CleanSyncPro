using Microsoft.AspNetCore.Http;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class UploadDocumentRequest
    {
        public int WorkerId { get; set; }
        public string Type { get; set; }
        public IFormFile File { get; set; }
    }
}
