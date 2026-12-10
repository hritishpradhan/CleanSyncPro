using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs; // Add this using

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Services.Interfaces
{
    public interface IOperationService
    {
        Task SendNotificationAsync(int workerId, string message);
        Task<IEnumerable<NotificationDto>> GetNotificationHistoryAsync(int workerId);
        (double Latitude, double Longitude)? GetLocation(int workerId);
        Task UpdateLocation(GpsUpdateDto gpsUpdate); // Add this
        Task<object> GetHeatmapDataAsync(HeatMapRequestDto criteria);// Add this

        void TriggerEmergency(int workerId, string type, string location);

        Task<EmergencyDto> GetLastEmergencyAsync(int workerId);


    }
}