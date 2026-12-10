using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;

namespace CleanSyncPro.Backend.Modules.Payments.Models
{
    public class PaymentRisk
    {
        [Key]
        public int RiskId { get; set; }

        public int UserId { get; set; }
        public decimal RiskScore { get; set; }
        public int DisputeCount { get; set; }
        public int ChargebackCount { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
