using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;

namespace CleanSyncPro.Backend.Modules.Payments.Models
{
    public class Subscription
    {
        [Key]
        public int SubscriptionId { get; set; }

        public int UserId { get; set; }
        public string PlanName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
