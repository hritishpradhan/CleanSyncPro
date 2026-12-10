using Microsoft.AspNetCore.Mvc;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DocumentController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        /// <summary>
        /// Uploads a worker document (e.g., ID, Certification).
        /// </summary>
        /// <param name="request">Upload details including file, type, and worker ID</param>
        [HttpPost("Upload")]
        public async Task<IActionResult> Upload([FromForm] UploadDocumentRequest request)
        {
            if (request.File == null || request.File.Length == 0)
                return BadRequest("No file uploaded.");

            var root = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var uploadPath = Path.Combine(root, "documents");
            Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(request.File.FileName)}";
            var fullPath = Path.Combine(uploadPath, fileName);
            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await request.File.CopyToAsync(stream);
            }

            var doc = new WorkerDocument
            {
                WorkerId = request.WorkerId,
                Type = request.Type,
                FilePath = $"/documents/{fileName}"
            };

            _context.WorkerDocuments.Add(doc);
            await _context.SaveChangesAsync();

            return Ok(doc);
        }

        /// <summary>
        /// Lists all uploaded documents.
        /// </summary>
        [HttpGet("List")]
        public async Task<IActionResult> ListDocuments()
        {
            var docs = await _context.WorkerDocuments.ToListAsync();
            return Ok(docs);
        }

        /// <summary>
        /// Downloads a specific document by ID.
        /// </summary>
        /// <param name="id">Document ID</param>
        [HttpGet("Download/{id}")]
        public async Task<IActionResult> Download(int id)
        {
            var doc = await _context.WorkerDocuments.FindAsync(id);
            if (doc == null)
                return NotFound();

            var root = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var path = Path.Combine(root, doc.FilePath.TrimStart('/'));
            if (!System.IO.File.Exists(path))
                return NotFound();

            var bytes = await System.IO.File.ReadAllBytesAsync(path);
            var fileName = Path.GetFileName(path);
            return File(bytes, "application/octet-stream", fileName);
        }

        /// <summary>
        /// Deletes a document by ID.
        /// </summary>
        /// <param name="id">Document ID</param>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var doc = await _context.WorkerDocuments.FindAsync(id);
            if (doc == null)
                return NotFound();

            var root = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            var path = Path.Combine(root, doc.FilePath.TrimStart('/'));
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);

            _context.WorkerDocuments.Remove(doc);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}

