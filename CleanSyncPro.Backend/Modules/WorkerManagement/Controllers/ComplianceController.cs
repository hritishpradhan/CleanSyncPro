using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComplianceController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ComplianceController(AppDbContext db) => _db = db;

        [HttpGet("{workerId}")]
        public async Task<IActionResult> GetCertificates(int workerId)
        {
            var certs = await _db.Certifications
                .Where(c => c.WorkerId == workerId)
                .ToListAsync();

            return Ok(certs);
        }

        [HttpPost]
        public async Task<IActionResult> AddCertificate([FromBody] CertificationsDto certDto)
        {
            // Ensure the worker exists before adding a certificate
            var workerExists = await _db.Workers.AnyAsync(w => w.WorkerId == certDto.WorkerId);
            if (!workerExists)
            {
                return NotFound($"Worker with id {certDto.WorkerId} not found.");
            }

            var cert = new Certifications
            {
                WorkerId = certDto.WorkerId,
                CertificateName = certDto.CertificateName,
                IssuingAuthority = certDto.IssuingAuthority,
                IssuedDate = certDto.IssuedDate,
                ExpiryDate = certDto.ExpiryDate
            };

            _db.Certifications.Add(cert);
            await _db.SaveChangesAsync();
           

            return CreatedAtAction(nameof(GetCertificates), new { workerId = cert.WorkerId }, cert);
        }
    }
}