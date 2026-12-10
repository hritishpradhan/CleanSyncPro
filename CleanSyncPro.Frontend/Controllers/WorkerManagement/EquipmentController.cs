using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class EquipmentController : Controller
    {
        private readonly HttpClient _httpClient;

        public EquipmentController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            int workerId = HttpContext.Session.GetInt32("UserId") ?? 0;

            ViewBag.WorkerId = workerId;

            var equipments = new List<EquipmentDto>();

            if (workerId == 0)
            {
                ViewBag.Error = "Worker ID not found in session. Please login again.";
                return View("~/Views/WorkerDashboard/Equipment.cshtml", equipments);
            }

            try
            {
                var response = await _httpClient.GetAsync("api/Equipment");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    equipments = JsonSerializer.Deserialize<List<EquipmentDto>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<EquipmentDto>();
                }
                else
                {
                    ViewBag.Error = "Could not load equipment data.";
                }
            }
            catch
            {
                ViewBag.Error = "Could not load equipment data.";
            }

            return View("~/Views/WorkerDashboard/Equipment.cshtml", equipments);
        }

    }
}
    

