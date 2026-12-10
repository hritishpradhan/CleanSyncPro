using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class DocumentController : Controller
    {
        private readonly HttpClient _httpClient;

        public DocumentController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
        }

        // ✅ GET: List all uploaded documents
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/Document/List");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Could not load documents.";
                return View(new List<CertificationsViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var documents = JsonSerializer.Deserialize<List<CertificationsViewModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<CertificationsViewModel>();

            return View(documents);
        }

        // ✅ POST: Upload a document
        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file, string type, int workerId)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "File is required.";
                return RedirectToAction("Index");
            }

            var form = new MultipartFormDataContent
            {
                { new StringContent(type), "Type" },
                { new StringContent(workerId.ToString()), "WorkerId" },
                { new StreamContent(file.OpenReadStream()), "File", file.FileName }
            };

            var response = await _httpClient.PostAsync("api/Document/Upload", form);
            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Document uploaded successfully.";
            }
            else
            {
                TempData["Error"] = "Upload failed.";
            }

            return RedirectToAction("Index");
        }

        // ✅ GET: Download a document by ID
        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            var response = await _httpClient.GetAsync($"api/Document/Download/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Download failed.";
                return RedirectToAction("Index");
            }

            var fileBytes = await response.Content.ReadAsByteArrayAsync();
            var fileName = $"document_{id}.pdf";
            return File(fileBytes, "application/pdf", fileName);
        }

        // ✅ DELETE: Delete a document
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Document/{id}");
            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Document deleted.";
            }
            else
            {
                TempData["Error"] = "Delete failed.";
            }

            return RedirectToAction("Index");
        }
    }
}
