using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using CleanSyncPro.Frontend.ViewModels.Dashboard;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System;
using System.Linq;
using CleanSyncPro.Frontend.ViewModels.IntelligentBooking;
using Microsoft.Extensions.Logging;

namespace CleanSyncPro.Frontend.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<DashboardController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
        }

        private bool IsAuthenticated()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            return !string.IsNullOrEmpty(token);
        }

        private bool HasRole(string requiredRole)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            return string.Equals(userRole, requiredRole, StringComparison.OrdinalIgnoreCase);
        }

        // ============================ USER DASHBOARD ============================
        public async Task<IActionResult> UserDashboard()
        {
            if (!IsAuthenticated() || !HasRole("consumer"))
                return RedirectToAction("Login", "Home");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserId = HttpContext.Session.GetString("UserId");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");

            var client = _httpClientFactory.CreateClient();
            var baseUrl = _configuration["BackendApi:BaseUrl"]?.TrimEnd('/') ?? "https://localhost:7287";
            var token = HttpContext.Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var viewModel = new UserDashboardViewModel();

            try
            {
                var input = new ScheduleInputDto
                {
                    Date = DateTime.UtcNow,
                    Region = "DefaultRegion",     // You may want to make this dynamic or from user context
                    ServiceType = "Home Cleaning" // Similarly dynamic if applicable
                };

                var response = await client.PostAsJsonAsync($"{baseUrl}/api/SchedulingApi/available-slots", input);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var slots = JsonConvert.DeserializeObject<List<ScheduleResponseDto>>(json);

                    if (slots != null && slots.Any())
                    {
                        var firstSlot = slots.First();
                        viewModel.ScheduledStartTime = firstSlot.ScheduledStartTime;
                        viewModel.ScheduledEndTime = firstSlot.ScheduledEndTime;
                        viewModel.AssignedResource = firstSlot.AssignedResource;
                        viewModel.SchedulingNotes = firstSlot.SchedulingNotes;
                    }
                }
                else
                {
                    _logger.LogWarning("Failed to fetch available slots for UserDashboard: StatusCode {StatusCode}", response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in UserDashboard while fetching available slots");
            }

            return View(viewModel);
        }

        // ============================ ADMIN DASHBOARD ============================
        public async Task<IActionResult> AdminDashboard()
        {
            if (!IsAuthenticated() || !HasRole("admin"))
                return RedirectToAction("Login", "Home");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserId = HttpContext.Session.GetString("UserId");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");

            var client = _httpClientFactory.CreateClient();
            var baseUrl = _configuration["BackendApi:BaseUrl"]?.TrimEnd('/') ?? "https://localhost:7287";
            var token = HttpContext.Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var viewModel = new AdminDashboardViewModel();

            try
            {
                // 1. Core dashboard summary
                var summaryResp = await client.GetAsync($"{baseUrl}/api/dashboard/summary");
                if (summaryResp.IsSuccessStatusCode)
                {
                    var json = await summaryResp.Content.ReadAsStringAsync();
                    viewModel = JsonConvert.DeserializeObject<AdminDashboardViewModel>(json) ?? new AdminDashboardViewModel();
                }
                else
                {
                    _logger.LogWarning("Failed to get dashboard summary: StatusCode {StatusCode}", summaryResp.StatusCode);
                }

                // 2. Waitlist Count
                var waitlistResp = await client.GetAsync($"{baseUrl}/api/schedulingapi/waitlist/count");
                if (waitlistResp.IsSuccessStatusCode && int.TryParse(await waitlistResp.Content.ReadAsStringAsync(), out var waitlistCount))
                {
                    viewModel.WaitlistEntries = waitlistCount;
                }

                // 3. Active Real-Time Bookings Count
                var realtimeResp = await client.GetAsync($"{baseUrl}/api/bookingapi/active-count");
                if (realtimeResp.IsSuccessStatusCode && int.TryParse(await realtimeResp.Content.ReadAsStringAsync(), out var activeBookings))
                {
                    viewModel.RealTimeActiveBookings = activeBookings;
                }

                // 4. Scheduled Jobs Count
                var jobsResp = await client.GetAsync($"{baseUrl}/api/schedulingapi/scheduled-jobs/count");
                if (jobsResp.IsSuccessStatusCode && int.TryParse(await jobsResp.Content.ReadAsStringAsync(), out var scheduledJobs))
                {
                    viewModel.TotalScheduledJobs = scheduledJobs;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in AdminDashboard");
            }

            return View(viewModel);
        }

        // ============================ WORKER DASHBOARD ============================
        public IActionResult WorkerDashboard()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserId = HttpContext.Session.GetString("UserId");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");

            return View();
        }
    }
}
