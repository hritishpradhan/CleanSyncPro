using System.Text;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Frontend.ViewModels.IntelligentBooking;

namespace CleanSyncPro.Frontend.Controllers.IntelligentBooking
{
    public class SchedulingController : Controller
    {
        private readonly HttpClient _httpClient;

        public SchedulingController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7287/"); // ✅ Match your backend base URL
        }

        // 🔁 Load available regions (from ResourceSchedule.Region)
        private async Task LoadRegionsAsync()
        {
            var response = await _httpClient.GetAsync("api/schedulingapi/regions");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                ViewBag.Regions = JsonConvert.DeserializeObject<List<string>>(json);
            }
            else
            {
                ViewBag.Regions = new List<string>();
            }
        }

        // 🔁 Load available service types (from ResourceSchedule.ServiceType)
        private async Task LoadServicesAsync()
        {
            var response = await _httpClient.GetAsync("api/schedulingapi/services");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                ViewBag.Services = JsonConvert.DeserializeObject<List<string>>(json);
            }
            else
            {
                ViewBag.Services = new List<string>();
            }
        }

        // ✅ GET: View available slots form
        [HttpGet]
        public async Task<IActionResult> ViewSlots()
        {
            var model = new SlotQueryViewModel
            {
                Date = DateTime.Today
            };

            await LoadRegionsAsync();
            await LoadServicesAsync();

            return View(model);
        }

        // ✅ POST: View available slots result
        [HttpPost]
        public async Task<IActionResult> ViewSlots(SlotQueryViewModel model)
        {
            await LoadRegionsAsync();
            await LoadServicesAsync();

            if (!ModelState.IsValid)
                return View(model);

            var dto = new ScheduleInputDto
            {
                Date = model.Date,
                Region = model.Region,
                ServiceType = model.ServiceType
            };

            var json = JsonConvert.SerializeObject(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/schedulingapi/available-slots", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to fetch available slots.";
            }
            else
            {
                var result = await response.Content.ReadAsStringAsync();
                var slots = JsonConvert.DeserializeObject<List<ScheduleResponseDto>>(result);
                ViewBag.Slots = slots ?? new List<ScheduleResponseDto>();
            }

            return View(model);
        }

        // ✅ GET: Schedule job
        [HttpGet]
        public IActionResult ScheduleJob()
        {
            var model = new SlotQueryViewModel
            {
                Date = DateTime.Today
            };
            return View(model);
        }

        // ✅ POST: Schedule job
        [HttpPost]
        public async Task<IActionResult> ScheduleJob(SlotQueryViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var scheduleRequest = new ScheduleRequestDto
            {
                PreferredStartTime = model.Date.AddHours(9),
                EstimatedDurationInHours = 2,
                Region = model.Region,
                ServiceType = model.ServiceType
            };

            var json = JsonConvert.SerializeObject(scheduleRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/schedulingapi/schedule-job", content);

            if (response.IsSuccessStatusCode)
                ViewBag.Message = "Job scheduled successfully.";
            else
                ViewBag.Error = "Failed to schedule job.";

            return View(model);
        }

        // ✅ GET: Waitlist Entries
        [HttpGet]
        public async Task<IActionResult> Waitlist()
        {
            var response = await _httpClient.GetAsync("api/schedulingapi/waitlist");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Unable to fetch waitlist.";
                return View(new List<WaitlistEntryViewModel>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var waitlist = JsonConvert.DeserializeObject<List<WaitlistEntryViewModel>>(json);

            return View(waitlist ?? new List<WaitlistEntryViewModel>());
        }

        // ✅ POST: Promote waitlist entry and assign worker
        [HttpPost]
        public async Task<IActionResult> Promote(int id)
        {
            var response = await _httpClient.PostAsync($"api/schedulingapi/waitlist/promote/{id}", null);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Worker assigned and waitlist promoted successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to promote waitlist entry. No worker available or entry not found.";
            }

            return RedirectToAction("Waitlist");
        }
    }
}
