using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    // Handles displaying and updating the logged-in worker's profile
    public class WorkerController : Controller
    {
        private readonly HttpClient _httpClient;

        public WorkerController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
        }

        // GET: show the worker's profile
        [HttpGet]
        public async Task<IActionResult> MyProfile()
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0)
            {
                return RedirectToAction("Login", "Account");
            }

            var response = await _httpClient.GetAsync($"api/Worker/{userId}");
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Could not load your profile.";
                return View("~/Views/WorkerDashboard/Worker.cshtml", new WorkerViewModel());
            }

            var json = await response.Content.ReadAsStringAsync();
            var worker = JsonSerializer.Deserialize<WorkerViewModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View("~/Views/WorkerDashboard/Worker.cshtml", worker);
        }

        // POST: update the worker's profile
        [HttpPost]
        public async Task<IActionResult> MyProfile(WorkerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/WorkerDashboard/Worker.cshtml", model);
            }

            var content = new StringContent(JsonSerializer.Serialize(model), Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"api/Worker/{model.WorkerId}", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Profile updated successfully.";
                return RedirectToAction("MyProfile");
            }

            ViewBag.Error = "Update failed.";
            return View("~/Views/WorkerDashboard/Worker.cshtml", model);
        }
    }
}
