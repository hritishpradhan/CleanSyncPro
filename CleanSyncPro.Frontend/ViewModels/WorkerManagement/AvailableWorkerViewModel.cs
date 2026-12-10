
namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class AvailableWorkerViewModel
    {
        public int WorkerId { get; set; }
        public string WorkerName { get; set; } = string.Empty;
        public string ResourceName { get; set; } = string.Empty;
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableTo { get; set; }
        public bool IsOverflowSlot { get; set; }
        public string Region { get; set; } = string.Empty;
        public string ServiceType { get; set; } = string.Empty;
    }
}
