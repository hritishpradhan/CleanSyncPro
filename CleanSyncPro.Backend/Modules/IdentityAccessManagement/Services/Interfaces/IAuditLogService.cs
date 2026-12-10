using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IdentityAccessManagement.Services.Interfaces
{
    public interface IAuditLogService
    {
        Task LogActionAsync(int userId, string action);
        Task LogActionAsync(int userId, string action, string details);
    }
}
