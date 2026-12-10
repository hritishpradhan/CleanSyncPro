namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class GpsUpdateDto
    {
        public int WorkerId { get; set; }
        public double Lat { get; set; }
        public double Lng { get; set; }
    }
}