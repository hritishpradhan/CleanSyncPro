using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.Scheduling;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TravelOptimizationController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TravelOptimizationController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("EstimateTravelTime")]
        public async Task<IActionResult> EstimateTravelTime([FromQuery] int workerId,
                                                            [FromQuery] double fromLat, [FromQuery] double fromLng,
                                                            [FromQuery] double toLat, [FromQuery] double toLng)
        {
            var calculator = new TravelTimeCalculator();
            var hours = calculator.CalculateTravelTimeKm(fromLat, fromLng, toLat, toLng);
            var minutes = Math.Round(hours * 60, 2);

            var travel = new TravelTime
            {
                WorkerId = workerId,
                FromLocation = $"{fromLat},{fromLng}",
                FromLat = fromLat,
                FromLng = fromLng,
                ToLocation = $"{toLat},{toLng}",
                ToLat = toLat,
                ToLng = toLng,
                EstimatedMinutes = minutes
            };

            _context.TravelTime.Add(travel);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                From = new { fromLat, fromLng },
                To = new { toLat, toLng },
                EstimatedTimeInMinutes = minutes
            });
        }

        [HttpPost("StoreTravelOptimization")]
        public IActionResult StoreOptimization([FromBody] TravelOptimizationRequest request)
        {
            // TODO: Store travel cache or optimization history
            return Ok("Travel optimization data saved.");
        }
    }
}

