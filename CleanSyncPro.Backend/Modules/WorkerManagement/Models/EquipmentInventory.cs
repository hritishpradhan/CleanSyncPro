//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
//{
//    public class EquipmentInventory
//    {
//        [Key]
//        public int EquipmentId { get; set; }

//        public int WorkerId { get; set; }
//        public string ItemName { get; set; }

//        [ForeignKey("WorkerId")]
//        public Worker Worker { get; set; }
//    }

//}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{



    public class EquipmentInventory
    {
        [Key]
        public int EquipmentId { get; set; }
        public int WorkerId { get; set; }
        public string ItemName { get; set; }
        [ForeignKey("WorkerId")]
        public Worker? Worker { get; set; }
    }


}



