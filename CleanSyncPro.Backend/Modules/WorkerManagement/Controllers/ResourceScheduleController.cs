using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResourceScheduleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ResourceScheduleController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ResourceSchedule/Available
        [HttpGet("Available")]
        public async Task<IActionResult> GetAvailableSchedules()
        {
            var now = DateTime.UtcNow;

            var schedules = await _context.ResourceSchedules
                .Include(rs => rs.Worker)
                .Where(rs => rs.AvailableFrom <= now && rs.AvailableTo >= now)
                .Select(rs => new AvailableWorkerDto
                {
                    WorkerId = rs.WorkerId,
                    WorkerName = rs.Worker.Name,
                    ResourceName = rs.ResourceName,
                    AvailableFrom = rs.AvailableFrom,
                    AvailableTo = rs.AvailableTo,
                    IsOverflowSlot = rs.IsOverflowSlot,
                    Region = rs.Region,
                    ServiceType = rs.ServiceType
                })
                .ToListAsync();

            return Ok(schedules);
        }
    }

}
