using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class TravelTimeController : Controller
    {
        private readonly HttpClient _httpClient;

        public TravelTimeController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new TravelTimeViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(TravelTimeViewModel model)
        {
            model.WorkerId = HttpContext.Session.GetInt32("UserId") ?? 0;

            if (!ModelState.IsValid)
                return View(model);

            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/Travel/Estimate", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Failed to estimate travel time.";
                return View(model);
            }

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<TravelTimeViewModel>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            model.EstimatedMinutes = result?.EstimatedMinutes ?? 0;
            ViewBag.Success = "Travel time estimated successfully.";

            return View(model);
        }
    }
}
