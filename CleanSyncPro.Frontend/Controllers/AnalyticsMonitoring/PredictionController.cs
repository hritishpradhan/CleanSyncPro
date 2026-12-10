using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CleanSyncPro.Frontend.ViewModels.AnalyticsMonitoring;

namespace CleanSyncPro.Frontend.Controllers.AnalyticsMonitoring
{
    public class PredictionController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public PredictionController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var baseUrl = (_configuration["BackendApi:BaseUrl"] ?? "https://localhost:7287").TrimEnd('/');
            TopCustomerViewModel? topCustomer = null;

            try
            {
                topCustomer = await _httpClient.GetFromJsonAsync<TopCustomerViewModel>($"{baseUrl}/api/prediction/top-customer");
            }
            catch
            {
                // ignore errors and show empty state
            }
            ViewBag.ApiBaseUrl = baseUrl;
            return View("~/Views/AnalyticsMonitoring/Prediction/Index.cshtml", topCustomer);
        }
    }
}

