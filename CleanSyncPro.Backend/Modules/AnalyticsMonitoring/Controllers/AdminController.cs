using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult AdminDashboard()
        {
            return View();
        }
    }
}
