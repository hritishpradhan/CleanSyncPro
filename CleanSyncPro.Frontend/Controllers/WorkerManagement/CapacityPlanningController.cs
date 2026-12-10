using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class CapacityPlanningController : Controller
    {
        private readonly HttpClient _httpClient;

        public CapacityPlanningController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("api/CapacityPlanning/SkillAllocations");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Failed to load allocations.";
                return View(new List<WorkforceManagementViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var allocations = JsonSerializer.Deserialize<List<WorkforceManagementViewModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(allocations);
        }

        [HttpGet]
        public IActionResult Assign()
        {
            return View(new SkillAssignmentRequest());
        }

        [HttpPost]
        public async Task<IActionResult> Assign(SkillAssignmentRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var jsonContent = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/CapacityPlanning/AssignWorker", jsonContent);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Worker assigned successfully.";
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Assignment failed.";
            return View(request);
        }
    }
}
