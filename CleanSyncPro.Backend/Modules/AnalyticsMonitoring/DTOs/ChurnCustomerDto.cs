namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs
{
    public class ChurnCustomerDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public int DaysSinceLastBooking { get; set; }
    }
}
