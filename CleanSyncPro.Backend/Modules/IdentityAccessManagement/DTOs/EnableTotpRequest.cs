using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class EnableTotpRequest
    {
        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string TotpCode { get; set; }
    }
}