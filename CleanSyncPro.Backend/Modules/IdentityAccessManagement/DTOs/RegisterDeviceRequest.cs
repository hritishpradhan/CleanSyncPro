using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class RegisterDeviceRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string DeviceFingerprint { get; set; }
    }
}