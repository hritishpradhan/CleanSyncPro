using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class LoginBackupCodeRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string BackupCode { get; set; }

        [Required]
        public string Role { get; set; }
    }
}