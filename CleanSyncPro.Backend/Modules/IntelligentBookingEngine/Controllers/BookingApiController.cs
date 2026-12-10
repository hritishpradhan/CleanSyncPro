using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingApiController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingApiController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        // ✅ POST: Create a new booking — always pending initially
        [HttpPost("create")]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequestDto request)
        {
            if (request == null)
                return BadRequest("Invalid booking data.");

            if (string.IsNullOrWhiteSpace(request.CustomerName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.ServiceType) ||
                string.IsNullOrWhiteSpace(request.Address))
            {
                return BadRequest("Required fields are missing.");
            }

            // Ensure status is pending by default
            request.Status = "Pending";

            var result = await _bookingService.CreateBookingAsync(request);

            if (result == null)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Booking could not be created."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Booking created and added to waitlist.",
                data = result
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _bookingService.GetBookingByIdAsync(id);
            return result != null ? Ok(result) : NotFound();
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _bookingService.GetAllBookingsAsync();
            return Ok(result);
        }
    }
}
