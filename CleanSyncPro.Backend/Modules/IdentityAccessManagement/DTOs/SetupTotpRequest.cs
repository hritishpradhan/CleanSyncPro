using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class SetupTotpRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}