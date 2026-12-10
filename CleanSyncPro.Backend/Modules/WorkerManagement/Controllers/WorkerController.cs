using System.Threading.Tasks;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkerController : ControllerBase
    {
        private readonly IWorkerService _workerService;

        public WorkerController(IWorkerService workerService)
        {
            _workerService = workerService;
        }

        /// <summary>
        /// Get worker profile by ID.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorker(int id)
        {
            var worker = await _workerService.GetWorkerByIdAsync(id);
            return worker != null ? Ok(worker) : NotFound();
        }

        /// <summary>
        /// Update worker profile.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorker(int id, [FromBody] Worker worker)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != worker.WorkerId)
            {
                return BadRequest("Worker ID mismatch");
            }

            var updated = await _workerService.UpdateWorkerAsync(worker);
            return updated ? Ok(worker) : NotFound();
        }
        [HttpGet]
        public async Task<IActionResult> GetAllWorkers()
        {
            var workers = await _workerService.GetAllWorkersAsync();
            return Ok(workers);
        }


    }
}
