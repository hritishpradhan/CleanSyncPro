namespace CleanSyncPro.Frontend.ViewModels.IdentityAccessManagement
{
    public class LoginResponse
    {
        public int UserId { get; set; }
        public string Email { get; set; }
        public string Token { get; set; } // optional, depending on backend
    }
}
