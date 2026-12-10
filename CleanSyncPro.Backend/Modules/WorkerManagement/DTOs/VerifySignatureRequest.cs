using Microsoft.AspNetCore.Http;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class VerifySignatureRequest
    {
        public IFormFile Document { get; set; }
    }
}
