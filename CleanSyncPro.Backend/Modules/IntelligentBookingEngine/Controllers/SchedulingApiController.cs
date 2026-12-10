using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CleanSyncPro.Modules.IntelligentBookingEngine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchedulingApiController : ControllerBase
    {
        private readonly ISchedulingService _schedulingService;
        private readonly IWaitlistRepository _waitlistRepository;

        public SchedulingApiController(
            ISchedulingService schedulingService,
            IWaitlistRepository waitlistRepository)
        {
            _schedulingService = schedulingService;
            _waitlistRepository = waitlistRepository;
        }

        /// <summary>
        /// Attempts to schedule a job directly using available workers from ResourceSchedule.
        /// </summary>
        [HttpPost("schedule-job")]
        public async Task<IActionResult> ScheduleJob([FromBody] ScheduleRequestDto request)
        {
            if (request == null)
                return BadRequest(new { message = "Request body cannot be null." });

            var result = await _schedulingService.ScheduleJobAsync(request);
            return Ok(result);
        }

        /// <summary>
        /// Fetch available time slots for a given region, service type, and date.
        /// </summary>
        [HttpPost("available-slots")]
        public async Task<IActionResult> GetAvailableSlots([FromBody] ScheduleInputDto input)
        {
            if (input == null)
                return BadRequest(new { message = "Input cannot be null." });

            var slots = await _schedulingService.GetAvailableSlotsAsync(input);
            return Ok(slots);
        }

        /// <summary>
        /// Get total number of waitlist entries.
        /// </summary>
        [HttpGet("waitlist/count")]
        public async Task<IActionResult> GetWaitlistCount()
        {
            var count = await _schedulingService.GetWaitlistCountAsync();
            return Ok(count);
        }

        /// <summary>
        /// Get total number of currently scheduled jobs.
        /// </summary>
        [HttpGet("scheduled-jobs/count")]
        public async Task<IActionResult> GetScheduledJobsCount()
        {
            var count = await _schedulingService.GetScheduledJobsCountAsync();
            return Ok(count);
        }

        /// <summary>
        /// Get the full list of current waitlist entries.
        /// </summary>
        [HttpGet("waitlist")]
        public async Task<IActionResult> GetWaitlist()
        {
            var waitlist = await _schedulingService.GetWaitlistAsync();
            return Ok(waitlist);
        }

        /// <summary>
        /// Get all unique regions available in ResourceSchedule.
        /// </summary>
        [HttpGet("regions")]
        public async Task<IActionResult> GetRegions()
        {
            var regions = await _schedulingService.GetDistinctRegionsAsync();
            return Ok(regions);
        }

        /// <summary>
        /// Get all unique service types available in ResourceSchedule.
        /// </summary>
        [HttpGet("services")]
        public async Task<IActionResult> GetServices()
        {
            var services = await _schedulingService.GetDistinctServiceTypesAsync();
            return Ok(services);
        }

        /// <summary>
        /// Promote a waitlist entry by assigning an available worker and creating a JobAssignment.
        /// </summary>
        [HttpPost("waitlist/promote/{id}")]
        public async Task<IActionResult> PromoteWaitlist(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Invalid waitlist ID." });

            var success = await _waitlistRepository.PromoteAndAssignWorkerAsync(id);

            if (!success)
                return NotFound(new { message = "No available worker." });

            return Ok(new { message = "Waitlist entry promoted and worker assigned successfully." });
        }
    }
}
