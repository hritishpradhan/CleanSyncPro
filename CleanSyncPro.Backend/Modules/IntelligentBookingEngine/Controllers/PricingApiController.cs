using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PricingApiController : ControllerBase
    {
        private readonly IPricingService _pricingService;

        public PricingApiController(IPricingService pricingService)
        {
            _pricingService = pricingService;
        }

        [HttpPost("calculate")]
        public async Task<IActionResult> CalculatePrice([FromBody] PriceQueryDto query)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid pricing query.");

            var result = await _pricingService.CalculatePriceAsync(query);
            return Ok(result);
        }
    }
}
