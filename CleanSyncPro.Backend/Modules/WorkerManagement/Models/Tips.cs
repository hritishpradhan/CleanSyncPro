using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class Tips
    {
        [Key]
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateReceived { get; set; }
        public string? FromCustomer { get; set; }
        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }
}
