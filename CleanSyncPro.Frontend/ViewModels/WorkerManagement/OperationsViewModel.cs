using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class OperationsViewModel
    {
        [Key]
        public int WorkerId { get; set; }
        public List<NotificationDto> NotificationHistory { get; set; } = new();
        public EmergencyDto? LastEmergency { get; set; }
        public object? CurrentGpsLocation { get; set; }
        public string? GpsErrorMessage { get; set; }

        // --- Properties for Form Bindings ---
        public NotificationDto NewNotification { get; set; } = new();
        public EmergencyDto NewEmergency { get; set; } = new();
        public GpsUpdateDto NewGpsUpdate { get; set; } = new();
    }
}
