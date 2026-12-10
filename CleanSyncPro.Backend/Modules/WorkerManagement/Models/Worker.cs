//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
//{
//    public class Worker
//    {
//        [Key]
//        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Auto-generate WorkerId in DB
//        public int WorkerId { get; set; }

//        [Required]
//        public string Name { get; set; }

//        [Required, EmailAddress]
//        public string Email { get; set; }

//        [Required, Phone]
//        public string Phone { get; set; }
//    }
//}

using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class Worker
    {
        [Key]
        public int WorkerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        [Phone]
        [MaxLength(20)]
        public string Phone { get; set; }

        public DateTime DateOfJoining { get; set; } = DateTime.UtcNow;

        public DateTime? LastLogin { get; set; }

        [MaxLength(50)]
        public string Tier { get; set; }

        [MaxLength(255)]
        public string SkillSet { get; set; }

        public bool IsAvailable { get; set; } = true;

        [MaxLength(255)]
        public string CurrentLocation { get; set; }

        [MaxLength(255)]
        public string EmergencyContact { get; set; }
    }

}
