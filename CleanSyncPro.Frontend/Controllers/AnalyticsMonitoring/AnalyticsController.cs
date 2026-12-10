using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CleanSyncPro.Frontend.ViewModels.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Frontend.Controllers
{
    public class AnalyticsController : Controller
    {
        private readonly HttpClient _httpClient;

        public AnalyticsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                AdminName = User.Identity?.Name ?? "Admin"
            };

            // Fetch Dashboard Summary
            var summaryResponse = await _httpClient.GetAsync("https://your-backend-url/api/analytics/dashboard-summary");
            if (summaryResponse.IsSuccessStatusCode)
            {
                var summaryJson = await summaryResponse.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(summaryJson);
                var root = jsonDoc.RootElement;

                model.TotalBookings = root.GetProperty("TotalBookings").GetInt32();
                model.ActiveSessions = root.GetProperty("ActiveSessions").GetInt32();
                model.DetectedAnomalies = root.GetProperty("DetectedAnomalies").GetInt32();
            }

            // Fetch Booking Trend Data
            var trendResponse = await _httpClient.GetAsync("https://your-backend-url/api/analytics/booking-trend");
            if (trendResponse.IsSuccessStatusCode)
            {
                var trendJson = await trendResponse.Content.ReadAsStringAsync();
                using var trendDoc = JsonDocument.Parse(trendJson);
                var root = trendDoc.RootElement;

                model.BookingTrendLabels = root.GetProperty("Labels").EnumerateArray().Select(l => l.GetString() ?? "").ToList();
                model.BookingTrendValues = root.GetProperty("Data").EnumerateArray().Select(d => d.GetInt32()).ToList();
            }

            // Fetch Worker Demand Forecast
            var forecastResponse = await _httpClient.GetAsync("https://your-backend-url/api/analytics/worker-demand-forecast");
            if (forecastResponse.IsSuccessStatusCode)
            {
                var forecastJson = await forecastResponse.Content.ReadAsStringAsync();
                using var forecastDoc = JsonDocument.Parse(forecastJson);
                var root = forecastDoc.RootElement;

                model.WorkerDemandLabels = root.GetProperty("Labels").EnumerateArray().Select(l => l.GetString() ?? "").ToList();
                model.WorkerDemandValues = root.GetProperty("Data").EnumerateArray().Select(d => d.GetInt32()).ToList();
            }

            // Fetch Worker Job Acceptance Rate
            var acceptanceResponse = await _httpClient.GetAsync("https://your-backend-url/api/analytics/worker-job-acceptance-rate");
            if (acceptanceResponse.IsSuccessStatusCode)
            {
                var acceptJson = await acceptanceResponse.Content.ReadAsStringAsync();
                using var acceptDoc = JsonDocument.Parse(acceptJson);
                var root = acceptDoc.RootElement;

                model.WorkerUtilizationRate = root.GetProperty("AcceptanceRate").GetDouble() / 100.0;
            }

            // Fetch Active KPI Alerts (latest 5)
            var alertsResponse = await _httpClient.GetAsync("https://your-backend-url/api/analytics/kpi-alerts");
            if (alertsResponse.IsSuccessStatusCode)
            {
                var alertsJson = await alertsResponse.Content.ReadAsStringAsync();

                // Deserialize to AnalyticsMonitoring.KpiAlertViewModel (assumes Threshold is string)
                var alertsRaw = JsonSerializer.Deserialize<List<CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring.KpiAlertViewModel>>(alertsJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (alertsRaw != null)
                {
                    // Map to Dashboard.KpiAlertViewModel with decimal parsing
                    model.KpiAlerts = alertsRaw.Select(a => new CleanSyncPro.Frontend.ViewModels.Dashboard.KpiAlertViewModel
                    {
                        KpiName = a.KpiName,
                        Threshold = decimal.TryParse(a.Threshold, out var val) ? val : 0m,
                        TriggeredAt = a.TriggeredAt,
                        Severity = a.Severity,
                        Details = a.Details
                    }).ToList();
                }
            }

            return View("~/Views/AnalyticsMonitoring/Analytics/Index.cshtml", model);
        }
    }
}
