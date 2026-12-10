using System;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class ResourceScheduleDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "WorkerId is required.")]
        public int WorkerId { get; set; }

        [Required(ErrorMessage = "Resource name is required.")]
        [StringLength(100)]
        public string ResourceName { get; set; } = string.Empty;

        [Required(ErrorMessage = "AvailableFrom is required.")]
        public DateTime AvailableFrom { get; set; }

        [Required(ErrorMessage = "AvailableTo is required.")]
        public DateTime AvailableTo { get; set; }

        public bool IsOverflowSlot { get; set; } = false;

        [Required(ErrorMessage = "Region is required.")]
        [StringLength(50)]
        public string Region { get; set; } = string.Empty;

        [Required(ErrorMessage = "ServiceType is required.")]
        [StringLength(50)]
        public string ServiceType { get; set; } = string.Empty;
    }

    public class UpdateAvailabilityDTO
    {
        [Required]
        public DateTime AvailableFrom { get; set; }

        [Required]
        public DateTime AvailableTo { get; set; }

        public bool IsOverflowSlot { get; set; } = false;

        [Required]
        [StringLength(50)]
        public string Region { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ServiceType { get; set; } = string.Empty;
    }
}
