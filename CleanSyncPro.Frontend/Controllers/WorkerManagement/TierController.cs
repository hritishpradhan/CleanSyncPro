using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class TierController : Controller
    {
        private readonly HttpClient _httpClient;

        public TierController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
        }

        // ✅ GET: All Worker Tiers
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/Tier");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Could not load tier data.";
                return View(new List<WorkerTierViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var tiers = JsonSerializer.Deserialize<List<WorkerTierViewModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<WorkerTierViewModel>();

            return View(tiers);
        }

        // ✅ GET: Edit tier info for a worker
        [HttpGet]
        public async Task<IActionResult> Edit(int workerId)
        {
            var response = await _httpClient.GetAsync($"api/Tier/{workerId}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Worker tier not found.";
                return RedirectToAction("Index");
            }

            var json = await response.Content.ReadAsStringAsync();
            var tier = JsonSerializer.Deserialize<WorkerTierViewModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(tier);
        }

        // ✅ POST: Save updated tier info
        [HttpPost]
        public async Task<IActionResult> Edit(WorkerTierViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/Tier/{model.WorkerId}", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Tier updated successfully.";
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Update failed.";
            return View(model);
        }
    }
}
