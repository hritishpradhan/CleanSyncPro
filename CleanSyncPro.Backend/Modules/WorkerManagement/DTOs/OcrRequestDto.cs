using Microsoft.AspNetCore.Http;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class OcrRequestDto
    {
        public IFormFile Document { get; set; }
    }
}
