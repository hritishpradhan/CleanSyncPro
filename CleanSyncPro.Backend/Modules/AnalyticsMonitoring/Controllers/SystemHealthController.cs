using Microsoft.AspNetCore.Mvc;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SystemHealthController : ControllerBase
    {
        private readonly ISystemHealthService _service;

        public SystemHealthController(ISystemHealthService service)
        {
            _service = service;
        }

        [HttpGet("metrics")]
        public ActionResult<IEnumerable<SystemMetricDto>> GetMetrics()
        {
            return Ok(_service.GetMetrics());
        }

        [HttpGet("response-time")]
        public ActionResult<long> GetResponseTime()
        {
            return Ok(_service.GetBackendResponseTime());
        }

        [HttpGet("workers-needed")]
        public ActionResult<int> GetWorkersNeeded()
        {
            return Ok(_service.GetWorkersNeededThisMonth());
        }

        [HttpGet("sla-alert")]
        public ActionResult<string> GetSlaAlert()
        {
            return Ok(_service.GetSlaAlert());
        }
    }
}
