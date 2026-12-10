// DTOs/SetupTotpResponse.cs - Update to include the current code:
namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class SetupTotpResponse
    {
        public string SecretKey { get; set; }
        public string QrCodeUri { get; set; }
        public string ManualEntryCode { get; set; }
        public string Message { get; set; }
        public string CurrentTotpCode { get; set; } // ADD THIS
        public string TestingNote { get; set; } // ADD THIS
    }
}
