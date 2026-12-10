using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;

namespace CleanSyncPro.Backend.Modules.Payments.Models
{
    public class FinancialTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string TaxDetails { get; set; }
        public string SplitDetails { get; set; }
        public bool AuthorizationHold { get; set; }

        public DateTime CreatedAt { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
