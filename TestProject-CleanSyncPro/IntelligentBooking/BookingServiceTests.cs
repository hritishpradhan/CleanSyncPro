using NUnit.Framework;
using Moq;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Implementations;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Services.Interfaces;

namespace CleanSyncPro.Tests.IntelligentBooking
{
    [TestFixture]
    public class BookingServiceTests
    {
        private AppDbContext _dbContext;
        private Mock<IPricingService> _pricingServiceMock;
        private Mock<ISchedulingService> _schedulingServiceMock;
        private Mock<IWaitlistRepository> _waitlistRepositoryMock;
        private BookingService _bookingService;

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _dbContext = new AppDbContext(options);
            _pricingServiceMock = new Mock<IPricingService>();
            _schedulingServiceMock = new Mock<ISchedulingService>();
            _waitlistRepositoryMock = new Mock<IWaitlistRepository>();

            _bookingService = new BookingService(
                _dbContext,
                _pricingServiceMock.Object,
                _schedulingServiceMock.Object,
                _waitlistRepositoryMock.Object
            );
        }

        [TearDown]
        public void TearDown()
        {
            _dbContext.Dispose();
        }

        [Test]
        public async Task CreateBookingAsync_ShouldAddBooking_WhenWithinWorkingHours()
        {
            var dto = new BookingRequestDto
            {
                CustomerName = "John Doe",
                Email = "john@example.com",
                ServiceType = "Cleaning",
                PreferredDateTime = new DateTime(2025, 8, 14, 10, 0, 0),
                Address = "Downtown",
                Notes = "Please be on time",
                UserId = 1
            };

            _pricingServiceMock
                .Setup(p => p.CalculateEstimatedPrice(dto.ServiceType, dto.PreferredDateTime))
                .ReturnsAsync(100);

            _schedulingServiceMock
                .Setup(s => s.ScheduleJobAsync(It.IsAny<ScheduleRequestDto>()))
                .ReturnsAsync(new ScheduleResponseDto
                {
                    ScheduledStartTime = dto.PreferredDateTime,
                    ScheduledEndTime = dto.PreferredDateTime.AddHours(2),
                    AssignedResource = "Team A",
                    SchedulingNotes = "Scheduled successfully"
                });

            var result = await _bookingService.CreateBookingAsync(dto);

            Assert.IsNotNull(result);
            Assert.AreEqual("John Doe", result.CustomerName);
            Assert.AreEqual("Pending", result.Status);

            var bookingInDb = await _dbContext.Bookings.FirstOrDefaultAsync();
            Assert.IsNotNull(bookingInDb);

            _waitlistRepositoryMock.Verify(w => w.AddAsync(It.IsAny<WaitlistEntry>()), Times.Once);
        }

        [Test]
        public async Task CreateBookingAsync_ShouldAddToWaitlist_WhenOutsideWorkingHours()
        {
            var dto = new BookingRequestDto
            {
                CustomerName = "Jane Doe",
                Email = "jane@example.com",
                ServiceType = "Cleaning",
                PreferredDateTime = new DateTime(2025, 8, 14, 23, 0, 0),
                Address = "Uptown",
                Notes = "Leave at reception",
                UserId = 2
            };

            _pricingServiceMock
                .Setup(p => p.CalculateEstimatedPrice(dto.ServiceType, dto.PreferredDateTime))
                .ReturnsAsync(120);

            var result = await _bookingService.CreateBookingAsync(dto);

            Assert.IsNotNull(result);
            Assert.AreEqual("Jane Doe", result.CustomerName);
            Assert.That(result.Notes, Does.Contain("outside working hours"));

            _waitlistRepositoryMock.Verify(w => w.AddAsync(It.IsAny<WaitlistEntry>()), Times.Once);
        }

        [Test]
        public async Task GetAllBookingsAsync_ShouldReturnAllBookings()
        {
            _dbContext.Bookings.AddRange(new List<Booking>
            {
                new Booking { CustomerName = "A", ServiceType = "Cleaning", Status = "Pending", Address = "Addr1", Email = "a@example.com", Notes = "Note1" },
                new Booking { CustomerName = "B", ServiceType = "Cleaning", Status = "Active", Address = "Addr2", Email = "b@example.com", Notes = "Note2" }
            });
            await _dbContext.SaveChangesAsync();

            var result = await _bookingService.GetAllBookingsAsync();

            Assert.AreEqual(2, result.Count);
        }

        [Test]
        public async Task GetBookingByIdAsync_ShouldReturnBooking_WhenExists()
        {
            var booking = new Booking
            {
                CustomerName = "Test",
                ServiceType = "Cleaning",
                Status = "Pending",
                Address = "AddrX",
                Email = "test@example.com",
                Notes = "Test notes"
            };
            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync();

            var result = await _bookingService.GetBookingByIdAsync(booking.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual("Test", result.CustomerName);
        }

        [Test]
        public async Task GetActiveBookingCountAsync_ShouldReturnCorrectCount()
        {
            _dbContext.Bookings.AddRange(new List<Booking>
            {
                new Booking { CustomerName = "Active1", Status = "Active", ServiceType = "Cleaning", Address = "AddrA", Email = "a1@example.com", Notes = "NoteA" },
                new Booking { CustomerName = "InProgress1", Status = "InProgress", ServiceType = "Cleaning", Address = "AddrB", Email = "a2@example.com", Notes = "NoteB" },
                new Booking { CustomerName = "Pending1", Status = "Pending", ServiceType = "Cleaning", Address = "AddrC", Email = "a3@example.com", Notes = "NoteC" }
            });
            await _dbContext.SaveChangesAsync();

            var count = await _bookingService.GetActiveBookingCountAsync();

            Assert.AreEqual(2, count);
        }
    }
}
