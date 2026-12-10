using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Frontend.Controllers.AnalyticsMonitoring
{
    public class SystemHealthController : Controller
    {
        private readonly IConfiguration _configuration;

        public SystemHealthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ✅ System Health Overview Page
        public IActionResult Index()
        {
            var baseUrl = (_configuration["BackendApi:BaseUrl"] ?? "https://localhost:7287").TrimEnd('/');
            ViewBag.ApiBaseUrl = baseUrl;
            return View("~/Views/AnalyticsMonitoring/SystemHealth/Index.cshtml");
        }


    }
}