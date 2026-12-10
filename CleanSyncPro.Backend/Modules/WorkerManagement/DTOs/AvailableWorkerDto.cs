namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class AvailableWorkerDto
    {
        public int WorkerId { get; set; }
        public string WorkerName { get; set; }
        public string ResourceName { get; set; }
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableTo { get; set; }
        public bool IsOverflowSlot { get; set; }
        public string Region { get; set; }
        public string ServiceType { get; set; }
    }
}
