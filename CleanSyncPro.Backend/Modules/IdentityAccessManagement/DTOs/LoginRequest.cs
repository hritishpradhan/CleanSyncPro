using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required(ErrorMessage = "Role is required")]
        [RegularExpression(@"^(consumer|worker|admin)$", ErrorMessage = "Role must be consumer, worker, or admin")]
        public string Role { get; set; }
    }
}