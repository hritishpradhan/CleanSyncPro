using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Frontend.ViewModels.IntelligentBooking
{
    public class SlotQueryViewModel
    {
        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required]
        public string Region { get; set; } = string.Empty;

        [Required]
        public string ServiceType { get; set; } = string.Empty;
    }
}
