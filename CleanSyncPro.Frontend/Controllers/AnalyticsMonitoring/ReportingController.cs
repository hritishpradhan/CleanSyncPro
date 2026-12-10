using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring;

namespace CleanSyncPro.Frontend.Controllers.AnalyticsMonitoring
{
    public class ReportingController : Controller
    {

        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public ReportingController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var baseUrl = _configuration["BackendApi:BaseUrl"] ?? "https://localhost:7287";
            List<ReportViewModel> reports = new();

            try
            {
                var dtos = await _httpClient.GetFromJsonAsync<List<ReportDto>>($"{baseUrl}/api/reporting/reports");
                if (dtos != null)
                {
                    reports = dtos
                        .OrderByDescending(r => r.CreatedAt)
                        .Take(10)
                        .Select(r => new ReportViewModel
                        {
                            ReportName = r.Title,
                            GeneratedDate = r.CreatedAt,
                            DownloadUrl = $"{baseUrl}/api/reporting/distribute/pdf?fromDate={r.CreatedAt:yyyy-MM-dd}&toDate={r.CreatedAt:yyyy-MM-dd}"
                        })
                        .ToList();
                }
            }
            catch
            {
                // Swallow exceptions for now and return empty list
            }

            ViewBag.Reports = reports;
            ViewBag.ApiBaseUrl = baseUrl;
            return View("~/Views/AnalyticsMonitoring/Reporting/Index.cshtml");
        }


        [HttpPost]
        public async Task<IActionResult> Generate(string reportName, DateTime fromDate, DateTime toDate)
        {

            var baseUrl = _configuration["BackendApi:BaseUrl"] ?? "https://localhost:7287";

            if (fromDate > toDate)
            {
                TempData["Error"] = "Start date must be before end date.";
                return RedirectToAction("Index");
            }

            var payload = new
            {
                ReportName = reportName,
                Format = "PDF",
                FromDate = fromDate,
                ToDate = toDate
            };

            try
            {
                await _httpClient.PostAsJsonAsync($"{baseUrl}/api/reporting/generate", payload);
                var response = await _httpClient.GetAsync($"{baseUrl}/api/reporting/distribute/pdf?fromDate={fromDate:yyyy-MM-dd}&toDate={toDate:yyyy-MM-dd}");
                if (response.IsSuccessStatusCode)
                {
                    var bytes = await response.Content.ReadAsByteArrayAsync();
                    var fileName = $"report_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.pdf";
                    return File(bytes, "application/pdf", fileName);
                }
                else
                {
                    TempData["Error"] = "No reports found in the selected date range.";
                }
            }
            catch
            {
                TempData["Error"] = "Failed to generate report.";
            }

            return RedirectToAction("Index");
        }

        public IActionResult Schedule()
        {
            return View("~/Views/AnalyticsMonitoring/Reporting/Schedule.cshtml");
        }

        private class ReportDto
        {
            public string Title { get; set; }
            public DateTime CreatedAt { get; set; }
        }
    }
}

