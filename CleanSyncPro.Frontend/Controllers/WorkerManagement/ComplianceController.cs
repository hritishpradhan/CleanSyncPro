using Azure;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using CleanSyncPro.Frontend.ViewModels.WorkerManagement;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CleanSyncPro.Frontend.Controllers.WorkerManagement
{
    public class ComplianceController : Controller
    {
        private readonly HttpClient _httpClient;

        public ComplianceController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5090/");
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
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

        private async Task<List<Certifications>> GetCertificatesAsync(int workerId)
        {
            var certificates = new List<Certifications>();
            try
            {
                
                var response = await _httpClient.GetAsync($"api/Compliance/{workerId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    certificates = JsonSerializer.Deserialize<List<Certifications>>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    }) ?? new List<Certifications>();
                }
                else
                {
                    ViewBag.Error = "Failed to load certifications.";
                }
            }

            
            catch
            {
            ViewBag.Error = "Failed to load certifications.";
        }

            
            return certificates;
        }

       
        // ✅ View certificates for a specific worker
        [HttpGet]
       
        public async Task<IActionResult> ViewCertificates(int workerId)
        {
           
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            var viewModel = new CertificationsViewModel
            {
                Certificates = await GetCertificatesAsync(workerId),
                NewCertificate = new Certifications
                {
                    WorkerId = workerId,
                    IssuedDate = DateTime.Today
                }
            };

            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            return View("~/Views/WorkerDashboard/ComplianceCertification.cshtml", viewModel);
        }

        // ✅ POST: Submit new certificate
        [HttpPost]
       
        public async Task<IActionResult> AddCertificate(CertificationsViewModel model)
        {
           
            if (!IsAuthenticated() || !HasRole("worker"))
                return RedirectToAction("Login", "Home");

            
            if (!ModelState.IsValid)
            {
                model.Certificates = await GetCertificatesAsync(model.NewCertificate.WorkerId);
                ViewBag.UserName = HttpContext.Session.GetString("UserName");
                return View("~/Views/WorkerDashboard/ComplianceCertification.cshtml", model);
            }

            
            var response = await _httpClient.PostAsJsonAsync("api/Compliance", model.NewCertificate);
            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Certificate added successfully.";
               
            }
            else
            {
                TempData["Error"] = "Failed to add certificate.";
            }

            
            return RedirectToAction(nameof(ViewCertificates), new { workerId = model.NewCertificate.WorkerId });
        }
    }
}