using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleConflictController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ScheduleConflictController(AppDbContext db) => _db = db;

        [HttpGet("{workerId}")]
        public async Task<IActionResult> GetConflicts(int workerId)
        {
            var conflicts = await _db.ScheduleConflict
                .Where(c => c.WorkerId == workerId)
                .ToListAsync();

            return Ok(conflicts);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ScheduleConflict conflict)
        {
            _db.ScheduleConflict.Add(conflict);
            await _db.SaveChangesAsync();
            return Ok(conflict);
        }
    }
}
