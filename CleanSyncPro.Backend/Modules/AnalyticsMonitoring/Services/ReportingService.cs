using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Reporting;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations
{
    public class ReportingService : IReportingService
    {
        private readonly AppDbContext _context;

        public ReportingService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Report> GetReports()
        {
            // Return only the latest 10 reports to avoid overwhelming the client
            return _context.Reports
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .ToList();
        }

        public Report GenerateReport(ReportQueryDto query)
        {
            
            var report = new Report
            {
                Title = string.IsNullOrWhiteSpace(query.ReportName)
                    ? $"Report_{DateTime.UtcNow:yyyyMMddHHmmss}"
                    : query.ReportName,
                Format = query.Format,
                Description = $"Data from {query.FromDate} to {query.ToDate}",
                CreatedAt = DateTime.UtcNow,
                FilePath = $"/reports/fake_{Guid.NewGuid()}.{query.Format.ToLower()}"
            };

            _context.Reports.Add(report);
            _context.SaveChanges();
            return report;
        }

        public async Task<string> GenerateShareLinkAsync(string chartName)
        {
            var sharer = new DashboardSharer();
            return await sharer.GenerateShareLinkAsync(chartName);
        }

        public async Task<IEnumerable<MonthlyBookingDto>> GetBookingsPerMonthAsync()
        {
            return await _context.Bookings
                .Where(b => b.ScheduledDateTime.HasValue)
                .GroupBy(b => new { Year = b.ScheduledDateTime.Value.Year, Month = b.ScheduledDateTime.Value.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new MonthlyBookingDto
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                    Count = g.Count()
                })
                .ToListAsync();
        }

        public async Task<ScheduledReport> DistributeScheduledReportAsync(Report report, string frequency, string recipients)
        {
            
            var scheduledReport = new ScheduledReport
            {
                ReportName = report.Title,
                Frequency = frequency,
                Recipients = recipients,
                NextRun = DateTime.UtcNow.AddDays(frequency.ToLower() == "daily" ? 1 : 7), // Simplified next run logic
                Status = "Active"
            };

            // This returns the created object and satisfies the async method signature.
            return await Task.FromResult(scheduledReport);
        }

        public async Task<byte[]> GenerateReportPdfAsync(DateTime fromDate, DateTime toDate)
        {
            var reportsInRange = await _context.Reports
                .Where(r => r.CreatedAt >= fromDate && r.CreatedAt <= toDate)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();

            if (!reportsInRange.Any())
                return Array.Empty<byte>();

            var lines = reportsInRange
                .Select(r => $"Title: {r.Title} | Created: {r.CreatedAt:yyyy-MM-dd HH:mm}")
                .ToList();

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);

                    page.Content().Column(col =>
                    {
                        col.Item().Text($"Report Summary {fromDate:yyyy-MM-dd} - {toDate:yyyy-MM-dd}")
                            .SemiBold().FontSize(20).AlignCenter();
                        col.Item().Text(" "); // spacing
                        foreach (var line in lines)
                            col.Item().Text(line);
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}
