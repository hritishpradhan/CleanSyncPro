using System;
using System.Linq;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using CleanSyncPro.Backend.Modules.IdentityAccessManagement.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace CleanSyncPro.Backend.Tests.Services
{
    public class PredictionServiceTests
    {
        private AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        private Booking CreateBooking(int id, int userId, DateTime date, decimal price = 10m)
        {
            return new Booking
            {
                Id = id,
                UserId = userId,
                CustomerName = "C",
                Email = "e@e.com",
                ServiceType = "S",
                PreferredDateTime = date,
                ScheduledDateTime = date,
                Address = "A",
                Notes = "N",
                EstimatedPrice = price,
                FinalPrice = price,
                Status = "Done"
            };
        }

        [Test]
        public async Task GetTopCustomerAsync_NoBookings_ReturnsNull()
        {
            // Arrange
            using var context = CreateContext();
            var service = new PredictionService(context);

            // Act
            var result = await service.GetTopCustomerAsync();

            // Assert
            Assert.IsNull(result);
        }

        [Test]
        public async Task GetTopCustomerAsync_ReturnsCustomerWithMostBookings()
        {
            // Arrange
            using var context = CreateContext();
            context.Users.AddRange(
                new User { UserId = 1, FullName = "A", Email = "a@a.com", Phone = "1", PasswordHash = "h" },
                new User { UserId = 2, FullName = "B", Email = "b@b.com", Phone = "2", PasswordHash = "h" }
            );
            context.Bookings.AddRange(
                CreateBooking(1, 1, DateTime.UtcNow),
                CreateBooking(2, 1, DateTime.UtcNow),
                CreateBooking(3, 2, DateTime.UtcNow)
            );
            context.SaveChanges();
            var service = new PredictionService(context);

            // Act
            var result = await service.GetTopCustomerAsync();

            // Assert
            Assert.That(result!.UserId, Is.EqualTo(1));
            Assert.That(result.BookingCount, Is.EqualTo(2));
        }

        [Test]
        public async Task GetFutureOrderValueAsync_CalculatesTenPercentGrowth()
        {
            // Arrange
            using var context = CreateContext();
            context.Bookings.AddRange(
                CreateBooking(1, 1, DateTime.UtcNow, 100m),
                CreateBooking(2, 1, DateTime.UtcNow, 50m)
            );
            context.SaveChanges();
            var service = new PredictionService(context);

            // Act
            var result = await service.GetFutureOrderValueAsync();

            // Assert
            Assert.That(result.CurrentValue, Is.EqualTo(150m));
            Assert.That(result.PredictedValue, Is.EqualTo(165m));
        }
    }
}

