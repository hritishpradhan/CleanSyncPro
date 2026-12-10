using System.Net.Http;
using System.Text;
using System.Text.Json;
using CleanSyncPro.Backend.Data;  // Add your DbContext namespace here
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.Quality;
using CleanSyncPro.Backend.Modules.WorkerManagement.Scheduling;
using CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class WorkerDashboardController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _context;  // EF Core DbContext

        public WorkerDashboardController(IHttpClientFactory factory, AppDbContext context)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
            _context = context;
        }

        private bool IsAuthenticated()
        {
            var token = HttpContext.Session.GetString("JwtToken");
            return !string.IsNullOrEmpty(token);
        }

        private bool HasRole(string requiredRole)
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            return userRole?.ToLower() == requiredRole.ToLower();
        }

        public IActionResult Index()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserId = HttpContext.Session.GetString("UserId");
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");

            return View("~/Views/WorkerDashboard/WorkerDashboard.cshtml");
        }

        public async Task<IActionResult> Worker()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            int workerId = HttpContext.Session.GetInt32("UserId") ?? 0;
            ViewBag.WorkerId = workerId;

            var workers = new List<Worker>();

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5090/");

                    var response = await client.GetAsync("api/Worker");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        workers = JsonSerializer.Deserialize<List<Worker>>(
                            json,
                            new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            }) ?? new List<Worker>();
                    }
                    else
                    {
                        ViewBag.Error = "Unable to fetch worker data.";
                    }
                }
            }
            catch
            {
                ViewBag.Error = "API call failed.";
            }
            var workerViewModels = workers.Select(w => new WorkerViewModel
            {
                Name = w.Name,
                Email = w.Email,
                Phone = w.Phone,
                EmergencyContact = w.EmergencyContact,
                SkillSet = w.SkillSet,
                Tier = w.Tier,
                CurrentLocation = w.CurrentLocation,
            }).ToList();

            return View(workerViewModels);
        }

        public async Task<IActionResult> DocumentsVerification()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            var docs = new List<DocumentsViewModel>();
            try
            {
                var response = await _httpClient.GetAsync("api/Document/List");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    docs = JsonSerializer.Deserialize<List<DocumentsViewModel>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<DocumentsViewModel>();
                }
                else
                {
                    ViewBag.Error = "Failed to load documents.";
                }
            }
            catch
            {
                ViewBag.Error = "Failed to load documents.";
            }

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(docs);
        }

        [HttpPost]
        public async Task<IActionResult> UploadDocument(IFormFile file, string type)
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "File is required.";
                return RedirectToAction(nameof(DocumentsVerification));
            }

            var workerId = HttpContext.Session.GetString("UserId") ?? "0";
            var form = new MultipartFormDataContent
            {
                { new StringContent(type ?? string.Empty), "Type" },
                { new StringContent(workerId), "WorkerId" },
                { new StreamContent(file.OpenReadStream()), "File", file.FileName }
            };

            try
            {
                var response = await _httpClient.PostAsync("api/Document/Upload", form);
                if (response.IsSuccessStatusCode)
                    TempData["Success"] = "Document uploaded successfully.";
                else
                    TempData["Error"] = "Upload failed.";
            }
            catch
            {
                TempData["Error"] = "Upload failed.";
            }

            return RedirectToAction(nameof(DocumentsVerification));
        }

        public async Task<IActionResult> CapacityPlanning()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            var viewModel = new WorkforceManagementViewModel();

            try
            {
                var response = await _httpClient.GetAsync("api/CapacityPlanning/SkillAllocations");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    viewModel.Allocations = JsonSerializer.Deserialize<List<WorkforceManagement>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<WorkforceManagement>();
                }
                else
                {
                    ViewBag.Error = "Failed to load allocations.";
                    viewModel.Allocations = new List<WorkforceManagement>();
                }
            }
            catch
            {
                ViewBag.Error = "Failed to load allocations.";
                viewModel.Allocations = new List<WorkforceManagement>();
            }

            viewModel.Assignment = new SkillAssignmentRequest();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(viewModel);
        }

        public IActionResult ComplianceCertification()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            var viewModel = new CertificationsViewModel
            {
                Certificates = new List<Certifications>()
            };

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(viewModel);
        }

        public IActionResult TravelTime()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            var model = new TravelTimeViewModel
            {
                FromLocation = string.Empty,
                ToLocation = string.Empty,
                EstimatedMinutes = 0
            };

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(model);
        }

        public IActionResult WorkerTips()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.WorkerId = HttpContext.Session.GetInt32("UserId") ?? 0;
            return View();
        }

        public async Task<IActionResult> WorkerTier()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            WorkerTierViewModel? tier = null;
            try
            {
                var workerId = HttpContext.Session.GetString("UserId") ?? "0";
                var response = await _httpClient.PostAsync($"api/Tier/{workerId}/evaluate", null);
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    tier = JsonSerializer.Deserialize<WorkerTierViewModel>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                }
                else
                {
                    ViewBag.Error = "Could not load tier data.";
                }
            }
            catch
            {
                ViewBag.Error = "Could not load tier data.";
            }

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(tier);
        }

        public IActionResult ScheduleConflict()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            var conflicts = new List<ScheduleConflictViewModel>();
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(conflicts);
        }

        public async Task<IActionResult> Equipment()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            int workerId = HttpContext.Session.GetInt32("UserId") ?? 0;
            ViewBag.WorkerId = workerId;

            var equipments = new List<EquipmentDto>();

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("http://localhost:5090/");

                    var response = await client.GetAsync("api/Equipment");

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        equipments = JsonSerializer.Deserialize<List<EquipmentDto>>(json, new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        }) ?? new List<EquipmentDto>();
                    }
                    else
                    {
                        ViewBag.Error = "Unable to fetch equipment data.";
                    }
                }
            }
            catch
            {
                ViewBag.Error = "API call failed.";
            }

            return View(equipments);
        }

        public IActionResult Performance()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            var model = new Performance(); // Or create a PerformanceViewModel if you use one
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(model);
        }

        public IActionResult VerificationStatus()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            var model = new VerificationStatusViewModel();
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Simulated OCR processing
            if (model.OcrDocument != null)
            {
                // Example logic, replace with API call
                model.OcrResult = "OCR processed successfully";
            }

            if (model.SignatureDocument != null)
            {
                model.SignatureStatus = "Valid Signature";
            }

            if (model.ClassificationDocument != null)
            {
                model.ClassificationResult = "Document classified as 'Work ID'";
            }

            if (!string.IsNullOrWhiteSpace(model.Metadata))
            {
                model.MetadataStatus = "Metadata validated";
            }

            return View(model);
        }

        public async Task<IActionResult> Operations()
        {
            // 1. Check for authentication first
            if (!IsAuthenticated() || !HasRole("worker"))
            {
                return RedirectToAction("Login", "Home");
            }

            var workerId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (workerId == 0)
            {
                TempData["Error"] = "Worker session not found. Please log in again.";
                return RedirectToAction("Login", "Home");
            }

            // 2. Create the ViewModel
            var viewModel = new OperationsViewModel();

            // 3. Fetch all necessary data from the API using relative paths
            try
            {
                // The BaseAddress ("http://localhost:5090/") is automatically prepended
                viewModel.NotificationHistory = await _httpClient.GetFromJsonAsync<List<NotificationDto>>(
                    $"api/Operations/Worker/{workerId}/Notifications") ?? new();

                viewModel.LastEmergency = await _httpClient.GetFromJsonAsync<EmergencyDto?>(
                    $"api/Operations/Emergency/{workerId}");

                viewModel.CurrentGpsLocation = await _httpClient.GetFromJsonAsync<object>(
                    $"api/Operations/TrackGPS/{workerId}");
            }
            catch (Exception ex)
            {
                viewModel.GpsErrorMessage = "Could not fetch initial data from API.";
                Console.WriteLine($"API Error: {ex.Message}");
            }

            // 4. Pass the populated ViewModel to the View
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(viewModel);
        }


        // GET: WorkerDashboard/WorkerAvailability
        [HttpGet]
        public async Task<IActionResult> WorkerAvailability()
        {
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            var resourceSchedules = await _context.ResourceSchedules
                .Include(rs => rs.Worker)
                .ToListAsync();

            var availabilityList = resourceSchedules.Select(rs => new ResourceScheduleViewModel
            {
                Id = rs.Id,
                WorkerId = rs.WorkerId,
                ResourceName = rs.ResourceName,
                AvailableFrom = rs.AvailableFrom,
                AvailableTo = rs.AvailableTo,
                IsOverflowSlot = rs.IsOverflowSlot,
                Region = rs.Region,
                ServiceType = rs.ServiceType,
                WorkerName = rs.Worker?.Name ?? "N/A"
            }).ToList();

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View(availabilityList);
        }

    }
}
