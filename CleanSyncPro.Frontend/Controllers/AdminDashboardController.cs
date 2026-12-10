using Microsoft.AspNetCore.Mvc;
using CleanSyncPro.Frontend.ViewModels.Dashboard;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging; // Add this for logging

namespace CleanSyncPro.Frontend.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AdminDashboardController> _logger;

        // Inject the logger
        public AdminDashboardController(IHttpClientFactory httpClientFactory, ILogger<AdminDashboardController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                AdminName = "Admin",
                RecentPayments = new List<PaymentInfoViewModel>(),
                SystemMetrics = new List<SystemMetricViewModel>()
            };

            try
            {
                var client = _httpClientFactory.CreateClient();

                // Make sure this port matches your backend's launchSettings.json
                var requestUrl = "https://localhost:7287/api/Analytics/dashboard-summary";

                // Log the URL we are about to call
                _logger.LogInformation("Attempting to call backend API at: {url}", requestUrl);

                var request = new HttpRequestMessage(HttpMethod.Get, requestUrl);
                var response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("API call was successful with status code: {statusCode}", response.StatusCode);
                    var jsonString = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation("API Response JSON: {json}", jsonString);

                    var summary = JsonConvert.DeserializeObject<dynamic>(jsonString);

                    model.TotalBookings = summary.TotalBookings;
                    model.ActiveSessions = summary.ActiveSessions;
                    model.DetectedAnomalies = summary.DetectedAnomalies;
                }
                else
                {
                    // Log the failure
                    _logger.LogWarning("API call to {url} failed with status code: {statusCode}", requestUrl, response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur during the API call
                _logger.LogError(ex, "An exception occurred while fetching dashboard data.");
            }

            return View("~/Views/Dashboard/AdminDashboard.cshtml", model);
        }
    }
}
