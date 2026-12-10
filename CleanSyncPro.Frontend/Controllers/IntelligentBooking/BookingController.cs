using System.Net.Http;
using System.Text;
using System.Text.Json;
using CleanSyncPro.Frontend.Models.IntelligentBooking;
using CleanSyncPro.Frontend.ViewModels.IntelligentBooking;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

// Aliases for DTOs
using BackendBookingDto = CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs.BookingDto;
using BookingRequestDto = CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs.BookingRequestDto;

namespace CleanSyncPro.Frontend.Controllers.IntelligentBooking
{
    public class BookingController : Controller
    {
        private readonly HttpClient _httpClient;

        public BookingController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7287/"); // Backend base URL
        }

        [HttpGet]
        public IActionResult Index(string serviceName)
        {
            ViewBag.PreSelectedService = serviceName;
            return View();
        }


        // ✅ GET: Book Now
        [HttpGet]
        public async Task<IActionResult> BookNow(string serviceType = "")
        {
            var viewModel = new BookingRequestViewModel
            {
                ServiceType = serviceType,
                PreferredDate = DateTime.Today
            };

            await PopulateAddressDropdown();
            return View(viewModel);
        }

        // ✅ POST: Book Now
        [HttpPost]
        public async Task<IActionResult> BookNow(BookingRequestViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateAddressDropdown();
                return View(vm);
            }

            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var dto = new BookingRequestDto
            {
                CustomerName = vm.CustomerName,
                Email = vm.Email,
                ServiceType = vm.ServiceType,
                Address = vm.Address,
                Notes = vm.Notes,
                PreferredDateTime = vm.PreferredDate.Date + vm.PreferredTime,
                UserId = userId,
                EstimatedPrice = null,
                FinalPrice = null,
                Status = null
            };

            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/bookingapi/create", content);

            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();

                bool isWaitlisted = string.IsNullOrWhiteSpace(responseJson) || responseJson == "null";

                // ✅ Pass booking status to the view via TempData
                TempData["IsWaitlisted"] = isWaitlisted;

                return RedirectToAction("BookingSuccess");
            }

            ViewBag.Error = "Booking failed. Please try again.";
            await PopulateAddressDropdown();
            return View(vm);
        }

        // ✅ Unified Success page
        public IActionResult BookingSuccess()
        {
            bool isWaitlisted = TempData["IsWaitlisted"] as bool? ?? false;
            ViewBag.IsWaitlisted = isWaitlisted;
            return View();
        }


        // ✅ Waitlist Success page
        public IActionResult WaitlistedSuccess()
        {
            return View();
        }

        // ✅ Load dynamic addresses from backend
        private async Task PopulateAddressDropdown()
        {
            var response = await _httpClient.GetAsync("api/schedulingapi/regions");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var addresses = JsonSerializer.Deserialize<List<string>>(json);
                ViewBag.Addresses = addresses ?? new List<string>();
            }
            else
            {
                ViewBag.Addresses = new List<string>();
            }
        }

        // ✅ Mapper: Backend DTO → Frontend DTO
        private BookingDto MapToFrontend(BackendBookingDto b)
        {
            return new BookingDto
            {
                Id = b.Id,
                UserId = b.UserId,
                ServiceType = b.ServiceType,
                BookingTime = DateTime.Now,
                PreferredDate = b.PreferredDateTime.Date,
                PreferredTime = b.PreferredDateTime.TimeOfDay,
                Address = b.Address,
                Notes = b.Notes,
                Status = b.Status,
                ScheduledDateTime = b.ScheduledDateTime
            };
        }
    }
}
