using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;

using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Modules.IntelligentBookingEngine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RulesApiController : ControllerBase
    {
        private readonly IRuleEngine _ruleEngine;

        public RulesApiController(IRuleEngine ruleEngine)
        {
            _ruleEngine = ruleEngine;
        }

        [HttpPost("evaluate")]
        public async Task<IActionResult> EvaluateRules([FromBody] BookingRequestDto request)
        {
            var result = await _ruleEngine.EvaluateRulesAsync(request);
            return Ok(result);
        }
    }
}
