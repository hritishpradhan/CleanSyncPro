using System;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class ResourceScheduleViewModel
    {
        public int Id { get; set; }

        [Required]
        public int WorkerId { get; set; }

        [Required]
        public string ResourceName { get; set; }

        [Required]
        [Display(Name = "Available From")]
        public DateTime AvailableFrom { get; set; }

        [Required]
        [Display(Name = "Available To")]
        public DateTime AvailableTo { get; set; }

        public bool IsOverflowSlot { get; set; }

        [Required]
        public string Region { get; set; }

        [Required]
        [Display(Name = "Service Type")]
        public string ServiceType { get; set; }

        public string WorkerName { get; set; } // For display only
    }
}
