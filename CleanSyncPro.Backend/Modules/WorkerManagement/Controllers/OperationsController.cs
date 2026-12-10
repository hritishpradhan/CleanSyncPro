using Microsoft.AspNetCore.Mvc;
using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OperationsController : ControllerBase
    {
        private readonly IOperationService _operationService;

        // ✅ The controller now has only one dependency, making it clean and simple.
        public OperationsController(IOperationService operationService)
        {
            _operationService = operationService;
        }

        [HttpPost("Notify")]
        public IActionResult Notify([FromBody] NotificationDto notification)
        {
            _operationService.SendNotificationAsync(notification.WorkerId, notification.Message);
            return Ok($"Notification sent successfully to Worker {notification.WorkerId}.");
        }

        /// <summary>
        /// ✅ NOTIFY (GET): Sends a real-time notification to a worker.
        /// Call with: /api/Operations/Notify?workerId=1&message=Hello
        /// </summary>
        [HttpGet("Worker/{workerId}/Notifications")]
        public async Task<IActionResult> GetNotificationHistory(int workerId)
        {
            var history = await _operationService.GetNotificationHistoryAsync(workerId);
            return Ok(history);
        }

        [HttpGet("TrackGPS/{workerId}")]
        public IActionResult TrackGPS(int workerId)
        {
            var location = _operationService.GetLocation(workerId);
            return location == null
                ? NotFound($"No real-time location found for Worker {workerId}.")
                : Ok(new { WorkerId = workerId, Latitude = location.Value.Latitude, Longitude = location.Value.Longitude });
        }

        [HttpPost("TrackGPS")]
        public async Task<IActionResult> UpdateGpsLocation([FromBody] GpsUpdateDto gpsUpdate)
        {
            await _operationService.UpdateLocation(gpsUpdate);
            return Ok("Location updated and logged successfully.");
        }

        [HttpGet("Heatmap")]
        public async Task<IActionResult> GetHeatmap([FromBody] HeatMapRequestDto heatMap)
        {
            var data = await _operationService.GetHeatmapDataAsync(heatMap);
            return Ok(data);
        }

        [HttpPost("Emergency")]
        public IActionResult EmergencyResponse([FromBody] EmergencyDto emergency)
        {
            _operationService.TriggerEmergency(emergency.WorkerId, emergency.IssueType,emergency.Location);
            return Ok($"Emergency alert for '{emergency.IssueType}' triggered for Worker {emergency.WorkerId}.");
        }

        [HttpGet("Emergency/{workerId}")]
        public async Task<IActionResult> GetLastEmergency(int workerId)
        {
            var lastEmergency = await _operationService.GetLastEmergencyAsync(workerId);

            if (lastEmergency == null)
            {
                return NotFound($"No emergency logs found for Worker {workerId}.");
            }

            return Ok(lastEmergency);
        }
    }
}