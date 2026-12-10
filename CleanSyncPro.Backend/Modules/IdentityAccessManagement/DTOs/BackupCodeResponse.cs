
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.DTOs
{
    public class BackupCodeResponse
    {
        public List<string> BackupCodes { get; set; } = new List<string>();
        public string Message { get; set; } = string.Empty;
    }
}
