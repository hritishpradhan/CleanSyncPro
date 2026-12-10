using System;
using System.Linq;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations;
using CleanSyncPro.Backend.Modules.IntelligentBookingEngine.Models;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace CleanSyncPro.Backend.Tests.Services
{
    public class AnalyticsServiceTests
    {
        private AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Test]
        public void GetActiveKpiAlerts_ReturnsLatestUnresolvedAlerts()
        {
            // Arrange
            using var context = CreateContext();
            var now = DateTime.UtcNow;
            context.KpiAlerts.AddRange(
                new KpiAlert { AlertId = 1, KpiName = "K1", Severity = "High", Details = "d", TriggeredAt = now.AddMinutes(-5) },
                new KpiAlert { AlertId = 2, KpiName = "K2", Severity = "High", Details = "d", TriggeredAt = now.AddMinutes(-4), ResolvedAt = now },
                new KpiAlert { AlertId = 3, KpiName = "K3", Severity = "High", Details = "d", TriggeredAt = now.AddMinutes(-3) },
                new KpiAlert { AlertId = 4, KpiName = "K4", Severity = "High", Details = "d", TriggeredAt = now.AddMinutes(-2) },
                new KpiAlert { AlertId = 5, KpiName = "K5", Severity = "High", Details = "d", TriggeredAt = now.AddMinutes(-1) },
                new KpiAlert { AlertId = 6, KpiName = "K6", Severity = "High", Details = "d", TriggeredAt = now }
            );
            context.SaveChanges();
            var service = new AnalyticsService(context);

            // Act
            var result = service.GetActiveKpiAlerts().ToList();

            // Assert
            Assert.That(result.Count, Is.EqualTo(5));
            Assert.That(result[0].AlertId, Is.EqualTo(6));
            Assert.That(result.Any(a => a.AlertId == 2), Is.False);
        }

        [Test]
        public async Task GetWorkerJobAcceptanceRateAsync_NoJobs_ReturnsZeroRate()
        {
            // Arrange
            using var context = CreateContext();
            var service = new AnalyticsService(context);

            // Act
            var result = await service.GetWorkerJobAcceptanceRateAsync();
            var rate = (double)result.GetType().GetProperty("AcceptanceRate")!.GetValue(result)!;

            // Assert
            Assert.That(rate, Is.EqualTo(0));
        }

        [Test]
        public async Task GetWorkerDemandForecastAsync_NoBookings_ReturnsZeroForecast()
        {
            // Arrange
            using var context = CreateContext();
            var service = new AnalyticsService(context);

            // Act
            var forecast = await service.GetWorkerDemandForecastAsync();

            // Assert
            Assert.That(forecast.Count(), Is.EqualTo(7));
            Assert.That(forecast.All(f => f.ExpectedWorkers == 0), Is.True);
        }
    }
}

