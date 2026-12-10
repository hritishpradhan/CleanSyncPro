using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Frontend.ViewModels.IntelligentBooking
{
    public class ScheduleInputViewModel
    {
        [Required]
        public int WorkerId { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public string Location { get; set; }
        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        public string Region { get; set; } = string.Empty;

        [Required]
        public string ServiceType { get; set; } = string.Empty;
    }
}
