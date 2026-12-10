using global::CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using global::CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class OperationsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _backendUrl = "https://localhost:7287";

        public OperationsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Operations/Index/{workerId}
        public async Task<IActionResult> Index(int workerId = 1)
        {
            var viewModel = new OperationsViewModel();
            var client = _httpClientFactory.CreateClient();
            try
            {
                // Fetch data from the API and populate the ViewModel
                viewModel.NotificationHistory = await client.GetFromJsonAsync<List<NotificationDto>>(
                    $"{_backendUrl}/api/Operations/Worker/{workerId}/Notifications") ?? new();

                viewModel.LastEmergency = await client.GetFromJsonAsync<EmergencyDto?>(
                    $"{_backendUrl}/api/Operations/Emergency/{workerId}");

                viewModel.CurrentGpsLocation = await client.GetFromJsonAsync<object>(
                    $"{_backendUrl}/api/Operations/TrackGPS/{workerId}");
            }
            catch (Exception ex)
            {
                viewModel.GpsErrorMessage = "Could not fetch initial data.";
                Console.WriteLine($"API Error: {ex.Message}");
            }

            // Send the populated ViewModel to the View
            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Notify(OperationsViewModel viewModel)
        {
            var client = _httpClientFactory.CreateClient();
            await client.PostAsJsonAsync($"{_backendUrl}/api/Operations/Notify", viewModel.NewNotification);
            return RedirectToAction("Index", new { workerId = viewModel.NewNotification.WorkerId });
        }

        [HttpPost]
        public async Task<IActionResult> TriggerEmergency(OperationsViewModel viewModel)
        {
            var client = _httpClientFactory.CreateClient();
            await client.PostAsJsonAsync($"{_backendUrl}/api/Operations/Emergency", viewModel.NewEmergency);
            return RedirectToAction("Index", new { workerId = viewModel.NewEmergency.WorkerId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateGps(OperationsViewModel viewModel)
        {
            var client = _httpClientFactory.CreateClient();
            await client.PostAsJsonAsync($"{_backendUrl}/api/Operations/TrackGPS", viewModel.NewGpsUpdate);
            return RedirectToAction("Index", new { workerId = viewModel.NewGpsUpdate.WorkerId });
        }
    }
}
