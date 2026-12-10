using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class VerificationController : Controller
    {
        private readonly HttpClient _httpClient;

        public VerificationController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new VerificationStatusViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(VerificationStatusViewModel vm)
        {
            var result = new VerificationStatusViewModel();

            // ✅ OCR
            if (vm.OcrDocument != null && vm.OcrDocument.Length > 0)
            {
                var ocrForm = new MultipartFormDataContent
                {
                    { new StreamContent(vm.OcrDocument.OpenReadStream()), "Document", vm.OcrDocument.FileName }
                };

                var response = await _httpClient.PostAsync("api/Verification/OCR", ocrForm);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var doc = JsonDocument.Parse(json);
                    result.OcrResult = doc.RootElement.GetProperty("Text").GetString();
                }
                else
                {
                    result.OcrResult = "OCR failed.";
                }
            }

            // ✅ Signature Verification
            if (vm.SignatureDocument != null && vm.SignatureDocument.Length > 0)
            {
                var form = new MultipartFormDataContent
                {
                    { new StreamContent(vm.SignatureDocument.OpenReadStream()), "Document", vm.SignatureDocument.FileName }
                };

                var response = await _httpClient.PostAsync("api/Verification/VerifySignature", form);
                result.SignatureStatus = response.IsSuccessStatusCode
                    ? "Signature is valid."
                    : "Signature verification failed.";
            }

            // ✅ Classification
            if (vm.ClassificationDocument != null && vm.ClassificationDocument.Length > 0)
            {
                var form = new MultipartFormDataContent
                {
                    { new StreamContent(vm.ClassificationDocument.OpenReadStream()), "Document", vm.ClassificationDocument.FileName }
                };

                var response = await _httpClient.PostAsync("api/Verification/Classify", form);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var doc = JsonDocument.Parse(json);
                    result.ClassificationResult = doc.RootElement.GetProperty("Classification").GetString();
                }
                else
                {
                    result.ClassificationResult = "Classification failed.";
                }
            }

            // ✅ Metadata Validation
            if (!string.IsNullOrEmpty(vm.Metadata))
            {
                var content = new StringContent(
                    JsonSerializer.Serialize(vm.Metadata),
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.PostAsync("api/Verification/ValidateMetadata", content);
                result.MetadataStatus = response.IsSuccessStatusCode
                    ? "Metadata validated."
                    : "Metadata validation failed.";
            }

            return View(result);
        }
    }
}
