//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
//{
//    public class WorkforceManagement
//    {
//        [Key]
//        public int ManagementId { get; set; }

//        public int WorkerId { get; set; }
//        public int Capacity { get; set; }

//        [ForeignKey("WorkerId")]
//        public Worker Worker { get; set; }
//    }

//}


using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class WorkforceManagement
    {
        [Key]
        public int ManagementId { get; set; }

        public int WorkerId { get; set; }

        // Capacity planning with skill-based allocation
        [MaxLength(100)]
        public string Skill { get; set; }

        public int Capacity { get; set; }
        public int MaxCapacity { get; set; }
        public DateTime EffectiveDate { get; set; }

        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }

}
