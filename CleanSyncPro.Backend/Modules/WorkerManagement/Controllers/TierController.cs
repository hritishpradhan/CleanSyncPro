using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using CleanSyncPro.Backend.Modules.WorkerManagement.Quality;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TierController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly TierEvaluator _evaluator = new();

        public TierController(AppDbContext db) => _db = db;

        [HttpGet("{workerId}")]
        public async Task<ActionResult<TierEvaluationDto>> GetTier(int workerId)
        {
            var tier = await _db.WorkerTier.FirstOrDefaultAsync(t => t.WorkerId == workerId);
            if (tier == null)
                return NotFound();

            return Ok(new TierEvaluationDto
            {
                WorkerId = workerId,
                CurrentTier = tier.CurrentTier,
                RecommendedTier = tier.RecommendedTier,
                Reason = tier.Reason
            });
        }

        [HttpPost("{workerId}/evaluate")]
        public async Task<ActionResult<TierEvaluationDto>> EvaluateTier(int workerId)
        {
            var worker = await _db.Workers.FindAsync(workerId);
            if (worker == null)
                return NotFound();

            var feedbacks = _db.Feedbacks.Where(f => f.WorkerId == workerId);
            var avgRating = feedbacks.Any() ? await feedbacks.AverageAsync(f => f.Rating) : 0;
            var taskCount = await _db.Tasks
                .Where(t => t.WorkerId == workerId && t.IsCompleted)
                .CountAsync();

            var score = avgRating * 100 + taskCount;
            var recommendedTier = _evaluator.EvaluateTier(score);
            var reason = $"Score: {score:F2} from {taskCount} tasks and rating {avgRating:F1}";

            var tier = await _db.WorkerTier.FirstOrDefaultAsync(t => t.WorkerId == workerId);
            if (tier == null)
            {
                tier = new WorkerTier { WorkerId = workerId };
                _db.WorkerTier.Add(tier);
            }

            tier.CurrentTier = worker.Tier;
            tier.RecommendedTier = recommendedTier;
            tier.Reason = reason;

            await _db.SaveChangesAsync();

            return Ok(new TierEvaluationDto
            {
                WorkerId = workerId,
                CurrentTier = tier.CurrentTier,
                RecommendedTier = tier.RecommendedTier,
                Reason = tier.Reason
            });
        }
    }
}
