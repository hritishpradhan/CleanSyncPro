using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportingController : ControllerBase
    {
        private readonly IReportingService _service;

        public ReportingController(IReportingService service)
        {
            _service = service;
        }

        [HttpPost("generate")]
        public IActionResult GenerateReport([FromBody] ReportQueryDto query)
        {
            return Ok(_service.GenerateReport(query));
        }

        [HttpGet("reports")]
        public ActionResult<IEnumerable<Report>> GetReports()
        {
            return Ok(_service.GetReports());
        }

        [HttpGet("bookings-per-month")]
        public async Task<ActionResult<IEnumerable<MonthlyBookingDto>>> GetBookingsPerMonth()
        {
            var data = await _service.GetBookingsPerMonthAsync();
            return Ok(data);
        }

        [HttpPost("share-chart")]
        public async Task<IActionResult> ShareChart([FromQuery] string chartName)
        {
            if (string.IsNullOrWhiteSpace(chartName))
                return BadRequest("Chart name is required.");

            var url = await _service.GenerateShareLinkAsync(chartName);
            return Ok(new { url });
        }


        [HttpPost("distribute")]
        public async Task<IActionResult> Distribute([FromBody] ReportDistributionRequestDto request)
        {
            if (request?.Report == null || string.IsNullOrWhiteSpace(request.Frequency) || string.IsNullOrWhiteSpace(request.Recipients))
                return BadRequest("Invalid distribution data.");

            var scheduled = await _service.DistributeScheduledReportAsync(request.Report, request.Frequency, request.Recipients);
            return Ok(new { success = true, scheduled });
        }

        [HttpGet("distribute/pdf")]
        public async Task<IActionResult> GetDistributionPdf([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            if (fromDate > toDate)
                return BadRequest("Invalid date range.");

            var pdf = await _service.GenerateReportPdfAsync(fromDate, toDate);
            if (pdf == null || pdf.Length == 0)
                return NotFound("No reports found in the specified date range.");
            var fileName = $"report_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}.pdf";
            return File(pdf, "application/pdf", fileName);
        }

    }
}
