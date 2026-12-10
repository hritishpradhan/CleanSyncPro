using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class OtpRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^(sms|email)$", ErrorMessage = "OtpType must be 'sms' or 'email'")]
        public string OtpType { get; set; } // "sms" or "email"
    }
}
