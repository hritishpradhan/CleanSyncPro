using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class VerifyOtpRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string OtpCode { get; set; }

        [Required]
        [RegularExpression(@"^(consumer|worker|admin)$", ErrorMessage = "Role must be consumer, worker, or admin")]
        public string Role { get; set; }

        public string DeviceFingerprint { get; set; }
    }
}
