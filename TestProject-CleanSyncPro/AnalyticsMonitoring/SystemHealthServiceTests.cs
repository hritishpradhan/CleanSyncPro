using System;
using System.Linq;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace CleanSyncPro.Backend.Tests.Services
{
    public class SystemHealthServiceTests
    {
        private AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        private Booking CreateBooking(int id, DateTime date)
        {
            return new Booking
            {
                Id = id,
                UserId = 1,
                CustomerName = "C",
                Email = "e@e.com",
                ServiceType = "S",
                PreferredDateTime = date,
                ScheduledDateTime = date,
                Address = "A",
                Notes = "N",
                EstimatedPrice = 10,
                FinalPrice = 10,
                Status = "Done"
            };
        }

        [Test]
        public void GetMetrics_ReturnsAllMetrics()
        {
            // Arrange
            using var context = CreateContext();
            context.SystemMetrics.AddRange(
                new SystemMetric { MetricId = 1, MetricType = "CPU", Value = 50, Timestamp = DateTime.UtcNow, Source = "s" },
                new SystemMetric { MetricId = 2, MetricType = "RAM", Value = 70, Timestamp = DateTime.UtcNow, Source = "s" }
            );
            context.SaveChanges();
            var service = new SystemHealthService(context);

            // Act
            var metrics = service.GetMetrics().ToList();

            // Assert
            Assert.That(metrics.Count, Is.EqualTo(2));
            Assert.That(metrics[0].MetricType, Is.EqualTo("CPU"));
        }

        [Test]
        public void GetWorkersNeededThisMonth_CalculatesCeiling()
        {
            // Arrange
            using var context = CreateContext();
            var now = DateTime.UtcNow;
            for (int i = 0; i < 25; i++)
            {
                context.Bookings.Add(CreateBooking(i + 1, now));
            }
            context.SaveChanges();
            var service = new SystemHealthService(context);

            // Act
            var workers = service.GetWorkersNeededThisMonth();

            // Assert
            Assert.That(workers, Is.EqualTo(3));
        }

        [Test]
        public void GetWorkersNeededThisMonth_NoBookings_ReturnsZero()
        {
            // Arrange
            using var context = CreateContext();
            var service = new SystemHealthService(context);

            // Act
            var workers = service.GetWorkersNeededThisMonth();

            // Assert
            Assert.That(workers, Is.EqualTo(0));
        }
    }
}

