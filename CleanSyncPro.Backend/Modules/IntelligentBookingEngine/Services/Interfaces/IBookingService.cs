using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces
{
    public interface IBookingService
    {
        /// <summary>
        /// Create a new booking.
        /// By default, the booking status will be 'Pending' and
        /// a corresponding WaitlistEntry will be created so that it can be assigned a worker later.
        /// </summary>
        /// <param name="dto">Booking request details</param>
        /// <returns>BookingDto object after creation</returns>
        Task<BookingDto> CreateBookingAsync(BookingRequestDto dto);

        /// <summary>
        /// Get all bookings in the system.
        /// </summary>
        Task<List<BookingDto>> GetAllBookingsAsync();

        /// <summary>
        /// Get booking by unique ID.
        /// </summary>
        Task<BookingDto?> GetBookingByIdAsync(int id);

        /// <summary>
        /// Get all bookings made by a specific user.
        /// </summary>
        Task<List<BookingDto>> GetBookingsByUserIdAsync(int userId);

        /// <summary>
        /// Get count of all active or in-progress bookings.
        /// </summary>
        Task<int> GetActiveBookingCountAsync();
    }
}
