using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class TipsController : Controller
    {
        private readonly HttpClient _httpClient;

        public TipsController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
        }

        // ✅ GET: Show all tips for current worker
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var workerId = HttpContext.Session.GetInt32("UserId");

            if (workerId == null || workerId == 0)
            {
                ViewBag.Message = "Worker ID is invalid.";
                return View(new List<TipDto>());
            }

            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            try
            {
                var response = await _httpClient.GetAsync($"api/Tips/{workerId}");


                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var tips = JsonConvert.DeserializeObject<List<TipDto>>(json);
                    return View(tips);
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    // No tips found — return empty list
                    return View(new List<TipDto>());
                }
                else
                {
                    ViewBag.Message = "Unable to load tips.";
                    return View(new List<TipDto>());
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Error loading tips: " + ex.Message;
                return View(new List<TipDto>());
            }
        }
    }



}


