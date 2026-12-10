using System.Diagnostics;
using CleanSyncPro.Frontend.Models;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Frontend.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index() => View();

        public IActionResult Privacy() => View();

        // Redirect any old login links to AuthController
        public IActionResult Login()
        {
            return RedirectToAction("Login", "Auth");
        }

        // Handle both GET and POST logout requests with a single method
        [HttpGet, HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() =>
            View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
