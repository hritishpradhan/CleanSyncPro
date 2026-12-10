using System;
using System.Linq;
using System.Threading.Tasks;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace CleanSyncPro.Backend.Tests.Services
{
    public class ReportingServiceTests
    {
        private AppDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Test]
        public void GetReports_ReturnsLatestTenReports()
        {
            // Arrange
            using var context = CreateContext();
            for (int i = 0; i < 12; i++)
            {
                context.Reports.Add(new Report { ReportId = i + 1, Title = $"R{i}", Format = "PDF", Description = "d", CreatedAt = DateTime.UtcNow.AddDays(-i), FilePath = "p" });
            }
            context.SaveChanges();
            var service = new ReportingService(context);

            // Act
            var reports = service.GetReports().ToList();

            // Assert
            Assert.That(reports.Count, Is.EqualTo(10));
            Assert.That(reports.First().CreatedAt, Is.GreaterThan(reports.Last().CreatedAt));
        }

        [Test]
        public void GenerateReport_EmptyName_UsesDefaultTitle()
        {
            // Arrange
            using var context = CreateContext();
            var service = new ReportingService(context);
            var query = new ReportQueryDto { ReportName = string.Empty, Format = "PDF", FromDate = DateTime.UtcNow.AddDays(-1), ToDate = DateTime.UtcNow };

            // Act
            var report = service.GenerateReport(query);

            // Assert
            Assert.That(report.Title, Does.StartWith("Report_"));
            Assert.That(context.Reports.Count(), Is.EqualTo(1));
        }

        [Test]
        public async Task GenerateReportPdfAsync_NoReports_ReturnsEmptyArray()
        {
            // Arrange
            using var context = CreateContext();
            var service = new ReportingService(context);

            // Act
            var bytes = await service.GenerateReportPdfAsync(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow);

            // Assert
            Assert.That(bytes, Is.Empty);
        }
    }
}

