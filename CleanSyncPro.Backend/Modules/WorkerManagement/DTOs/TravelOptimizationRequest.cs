using Microsoft.AspNetCore.Http;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class TravelOptimizationRequest
    {
        public int WorkerId { get; set; }
        public string RouteId { get; set; }
        public double EstimatedMinutes { get; set; }
    }

}
