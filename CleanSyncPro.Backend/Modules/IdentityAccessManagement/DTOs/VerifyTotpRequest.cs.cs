using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class VerifyTotpRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string TotpCode { get; set; }

        [Required]
        [RegularExpression(@"^(consumer|worker|admin)$")]
        public string Role { get; set; }

        public string DeviceFingerprint { get; set; }
    }
}