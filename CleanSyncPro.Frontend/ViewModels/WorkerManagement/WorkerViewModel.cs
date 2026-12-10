using System;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class WorkerViewModel
    {
        public int WorkerId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; }

        [Required]
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; }

        public string Tier { get; set; }

        [StringLength(255)]
        public string SkillSet { get; set; }

        public bool IsAvailable { get; set; }

        [StringLength(255)]
        public string CurrentLocation { get; set; }

        [StringLength(255)]
        public string EmergencyContact { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateOfJoining { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? LastLogin { get; set; }
    }
}
