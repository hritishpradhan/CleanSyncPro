using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class DisableTotpRequest
    {
        [Required]
        public string CurrentPassword { get; set; }
    }
}