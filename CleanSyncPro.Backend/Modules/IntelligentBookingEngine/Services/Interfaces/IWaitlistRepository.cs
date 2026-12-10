using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces
{
    public interface IWaitlistRepository
    {
        /// <summary>
        /// Adds a waitlist entry directly.
        /// </summary>
        Task AddAsync(WaitlistEntry entry);

        /// <summary>
        /// Adds a booking directly to the waitlist.
        /// </summary>
        Task AddBookingToWaitlistAsync(Booking booking);

        /// <summary>
        /// Retrieves all current waitlist entries.
        /// </summary>
        Task<List<WaitlistEntry>> GetAllAsync();

        /// <summary>
        /// Promotes a waitlist entry to a job assignment.
        /// </summary>
        Task<bool> PromoteAndAssignWorkerAsync(int waitlistId);

        /// <summary>
        /// Removes a waitlist entry by its ID.
        /// </summary>
        Task<bool> RemoveFromWaitlistAsync(int waitlistId);
    }
}
