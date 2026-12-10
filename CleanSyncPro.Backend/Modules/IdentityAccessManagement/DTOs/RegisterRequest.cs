using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class RegisterRequest
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Password { get; set; }

        [Required(ErrorMessage = "Role is required")]
        [RegularExpression(@"^(consumer|worker|admin)$", ErrorMessage = "Role must be consumer, worker, or admin")]
        public string Role { get; set; }
    }
}