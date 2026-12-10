using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class ScheduleConflict
    {
        [Key]
        public int Id { get; set; }
        public int WorkerId { get; set; }

        [Required]
        public DateTime ConflictDate { get; set; }

        [Required]
        public string ConflictType { get; set; } // e.g., "Double Booking", "Overlapping Time"

        public string Description { get; set; }

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }
    

}
