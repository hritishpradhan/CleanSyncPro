using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CapacityPlanningController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CapacityPlanningController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("SkillAllocations")]
        public async Task<IActionResult> GetSkillAllocations()
        {
            var allocations = await _context.WorkforceManagements
                .Include(w => w.Worker)
                .ToListAsync();

            return Ok(allocations);
        }

        [HttpPost("AssignWorker")]
        public async Task<IActionResult> AssignWorker([FromBody] SkillAssignmentRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var allocation = new WorkforceManagement
            {
                WorkerId = request.WorkerId,
                Skill = request.RequiredSkills?.FirstOrDefault() ?? "General",
                Capacity = 0,
                MaxCapacity = 100,
                EffectiveDate = DateTime.UtcNow
            };

            _context.WorkforceManagements.Add(allocation);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Worker {request.WorkerId} assigned to task {request.TaskId}", allocationId = allocation.ManagementId });
        }
    }
}
