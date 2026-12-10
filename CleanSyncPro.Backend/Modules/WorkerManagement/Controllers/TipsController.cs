using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TipsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TipsController(AppDbContext db) => _db = db;

        /// <summary>
        /// Get all tips received by a worker.
        /// </summary>
        [HttpGet("{workerId}")]
        
        public async Task<ActionResult<IEnumerable<TipDto>>> GetByWorker(int workerId)
        {
            var tips = await _db.Tips
                .AsNoTracking()
                .Where(t => t.WorkerId == workerId)
                .Select(t => new TipDto
                {
                    Id = t.Id,
                    WorkerId = t.WorkerId,
                    Amount = t.Amount,
                    DateReceived = t.DateReceived,
                    FromCustomer = t.FromCustomer
                })
                .ToListAsync();

            if (!tips.Any())
                return NotFound();

            return Ok(tips);
        }

        /// <summary>
        /// Get the total amount of tips received by a worker.
        /// </summary>
        [HttpGet("total/{workerId}")]
        public async Task<ActionResult<TipTotalDto>> GetTotalByWorker(int workerId)
        {
            var total = await _db.Tips
                .Where(t => t.WorkerId == workerId)
                .SumAsync(t => (decimal?)t.Amount) ?? 0m;

            return Ok(new TipTotalDto { WorkerId = workerId, Total = total });
        }

        /// <summary>
        /// Add a tip entry for a worker.
        /// </summary>
        [HttpPost]
        
        public async Task<ActionResult<TipDto>> Add([FromBody] TipDto tipDto)
        {
            var tip = new Tips
            {
                WorkerId = tipDto.WorkerId,
                Amount = tipDto.Amount,
                DateReceived = tipDto.DateReceived,
                FromCustomer = tipDto.FromCustomer
            };

            _db.Tips.Add(tip);
            await _db.SaveChangesAsync();

            tipDto.Id = tip.Id;
            return Ok(tipDto);
        }
    }
}
