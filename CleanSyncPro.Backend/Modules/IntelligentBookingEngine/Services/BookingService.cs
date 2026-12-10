using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Implementations
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _dbContext;
        private readonly IPricingService _pricingService;
        private readonly ISchedulingService _schedulingService;
        private readonly IWaitlistRepository _waitlistRepository;

        public BookingService(
            AppDbContext dbContext,
            IPricingService pricingService,
            ISchedulingService schedulingService,
            IWaitlistRepository waitlistRepository)
        {
            _dbContext = dbContext;
            _pricingService = pricingService;
            _schedulingService = schedulingService;
            _waitlistRepository = waitlistRepository;
        }

        public async Task<BookingDto?> CreateBookingAsync(BookingRequestDto dto)
        {
            // Step 1: Price calculation
            var estimatedPrice = await _pricingService.CalculateEstimatedPrice(dto.ServiceType, dto.PreferredDateTime);
            var finalPrice = estimatedPrice;

            // Step 2: Ensure preferred time is within 8 AM - 10 PM
            if (dto.PreferredDateTime.Hour < 8 || dto.PreferredDateTime.Hour >= 22)
            {
                return await AddToWaitlistAndReturnBooking(dto, estimatedPrice, finalPrice, null, "Preferred time is outside working hours");
            }

            // Step 3: Attempt scheduling (we still run it to get a suggested slot if possible)
            var scheduleResult = await _schedulingService.ScheduleJobAsync(new ScheduleRequestDto
            {
                PreferredStartTime = dto.PreferredDateTime,
                EstimatedDurationInHours = 2,
                Region = dto.Address,
                ServiceType = dto.ServiceType
            });

            // Step 4: Always create booking as Pending
            var booking = new Booking
            {
                CustomerName = dto.CustomerName,
                Email = dto.Email,
                ServiceType = dto.ServiceType,
                PreferredDateTime = dto.PreferredDateTime,
                ScheduledDateTime = scheduleResult?.ScheduledStartTime, // may be null or suggested
                Address = dto.Address,
                Notes = dto.Notes,
                EstimatedPrice = estimatedPrice,
                FinalPrice = finalPrice,
                Status = "Pending", // Always pending until manually promoted
                UserId = dto.UserId
            };

            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync();

            // Step 5: Always add to waitlist immediately
            await _waitlistRepository.AddAsync(new WaitlistEntry
            {
                CustomerName = booking.CustomerName,
                ServiceType = booking.ServiceType,
                RequestedDate = booking.PreferredDateTime,
                PriorityLevel = "Medium",
                AddedTime = DateTime.UtcNow,
                Status = "Waiting",
                Booking = booking
            });

            return MapToDto(booking);
        }

        private async Task<BookingDto?> AddToWaitlistAndReturnBooking(
            BookingRequestDto dto, decimal estimatedPrice, decimal finalPrice,
            DateTime? scheduledTime, string reason)
        {
            var booking = new Booking
            {
                CustomerName = dto.CustomerName,
                Email = dto.Email,
                ServiceType = dto.ServiceType,
                PreferredDateTime = dto.PreferredDateTime,
                ScheduledDateTime = scheduledTime,
                Address = dto.Address,
                Notes = $"{dto.Notes} | Note: {reason}",
                EstimatedPrice = estimatedPrice,
                FinalPrice = finalPrice,
                Status = "Pending", // Always pending
                UserId = dto.UserId
            };

            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync();

            await _waitlistRepository.AddAsync(new WaitlistEntry
            {
                CustomerName = booking.CustomerName,
                ServiceType = booking.ServiceType,
                RequestedDate = booking.PreferredDateTime,
                PriorityLevel = "Medium",
                AddedTime = DateTime.UtcNow,
                Status = "Waiting",
                Booking = booking
            });

            return MapToDto(booking);
        }

        public async Task<List<BookingDto>> GetAllBookingsAsync()
        {
            var bookings = await _dbContext.Bookings.ToListAsync();
            return bookings.Select(MapToDto).ToList();
        }

        public async Task<BookingDto?> GetBookingByIdAsync(int id)
        {
            var booking = await _dbContext.Bookings.FindAsync(id);
            return booking != null ? MapToDto(booking) : null;
        }

        public async Task<List<BookingDto>> GetBookingsByUserIdAsync(int userId)
        {
            var bookings = await _dbContext.Bookings
                .Where(b => b.UserId == userId)
                .ToListAsync();

            return bookings.Select(MapToDto).ToList();
        }

        public async Task<int> GetActiveBookingCountAsync()
        {
            return await _dbContext.Bookings
                .CountAsync(b => b.Status == "Active" || b.Status == "InProgress");
        }

        private BookingDto MapToDto(Booking b)
        {
            return new BookingDto
            {
                Id = b.Id,
                CustomerName = b.CustomerName,
                Email = b.Email,
                ServiceType = b.ServiceType,
                PreferredDateTime = b.PreferredDateTime,
                ScheduledDateTime = b.ScheduledDateTime,
                Address = b.Address,
                EstimatedPrice = b.EstimatedPrice,
                FinalPrice = b.FinalPrice,
                Status = b.Status,
                Notes = b.Notes,
                UserId = b.UserId
            };
        }
    }
}
