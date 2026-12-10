using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Controllers
{
    [ApiController]
    [Route("api/jobassignments")]
    public class JobAssignmentApiController : ControllerBase
    {
        private readonly IJobAssignmentService _jobAssignmentService;

        public JobAssignmentApiController(IJobAssignmentService jobAssignmentService)
        {
            _jobAssignmentService = jobAssignmentService;
        }

        // GET: api/jobassignments
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var jobAssignments = await _jobAssignmentService.GetAllJobAssignmentsAsync();
            return Ok(jobAssignments);
        }
    }
}
