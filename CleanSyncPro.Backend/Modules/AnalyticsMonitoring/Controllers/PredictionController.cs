using Microsoft.AspNetCore.Mvc;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionController : ControllerBase
    {
        private readonly IPredictionService _service;

        public PredictionController(IPredictionService service)
        {
            _service = service;
        }

        [HttpGet("models")]
        public ActionResult<IEnumerable<PredictionModelDto>> GetModels()
        {
            return Ok(_service.GetPredictionModels());
        }

        [HttpGet("top-customer")]
        public async Task<ActionResult<TopCustomerDto?>> GetTopCustomer()
        {
            var topCustomer = await _service.GetTopCustomerAsync();

            if (topCustomer == null)
            {
                return Ok(new { Message = "No bookings found" });
            }

            return Ok(topCustomer);
        }

        [HttpGet("churn-customer")]
        public async Task<ActionResult<ChurnCustomerDto?>> GetChurnCustomer()
        {
            var churnCustomer = await _service.GetChurnCustomerAsync();

            if (churnCustomer == null)
            {
                return Ok(new { Message = "No bookings found" });
            }

            return Ok(churnCustomer);
        }

        [HttpGet("future-order-value")]
        public async Task<ActionResult<FutureOrderValueDto>> GetFutureOrderValue()
        {
            var value = await _service.GetFutureOrderValueAsync();
            return Ok(value);
        }
    }
}

