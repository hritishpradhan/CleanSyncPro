using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class EquipmentDto
    {
        public int EquipmentId { get; set; }
        public int WorkerId { get; set; }
        public string ItemName { get; set; }
    }

}
