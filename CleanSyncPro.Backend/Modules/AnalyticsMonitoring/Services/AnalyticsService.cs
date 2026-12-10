using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly AppDbContext _context;

        public AnalyticsService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<AnalyticsEventDto> GetAllEvents()
        {
            return _context.AnalyticsEvents.Select(e => new AnalyticsEventDto
            {
                EventId = e.EventId,
                EventType = e.EventType,
                Metadata = e.Metadata,
                Timestamp = e.Timestamp,
                UserId = e.UserId
            });
        }

        public IEnumerable<KpiAlert> GetActiveKpiAlerts()
        {
            // Return only the latest 5 unresolved alerts
            return _context.KpiAlerts
                .Where(a => a.ResolvedAt == null)
                .OrderByDescending(a => a.TriggeredAt)
                .Take(5)
                .ToList();
        }

        public async Task<object> GetWorkerJobAcceptanceRateAsync()
        {
            // Calculate job acceptance rate for the last 30 days
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);

            // Get all job assignments in the last 30 days
            var totalJobsOffered = await _context.JobAssignments
                .Where(ja => ja.ScheduledStartTime >= thirtyDaysAgo)
                .CountAsync();

            // Get accepted jobs (assuming jobs with bookings are accepted)
            var acceptedJobs = await _context.JobAssignments
                .Where(ja => ja.ScheduledStartTime >= thirtyDaysAgo && ja.Booking != null)
                .CountAsync();

            // Calculate acceptance rate
            var acceptanceRate = totalJobsOffered > 0 ? (double)acceptedJobs / totalJobsOffered * 100 : 0;
            var roundedRate = Math.Round(acceptanceRate, 2);

            return new
            {
                AcceptanceRate = roundedRate,
                TotalJobsOffered = totalJobsOffered,
                AcceptedJobs = acceptedJobs,
                Period = "Last 30 days"
            };
        }

        public async Task<IEnumerable<WorkerDemandForecastDto>> GetWorkerDemandForecastAsync()
        {
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

            var dailyCounts = await _context.Bookings
                .Where(b => b.ScheduledDateTime >= thirtyDaysAgo)
                .GroupBy(b => b.ScheduledDateTime)
                .Select(g => g.Count())
                .ToListAsync();

            var averagePerDay = dailyCounts.Any() ? dailyCounts.Average() : 0;
            var roundedAverage = (int)Math.Ceiling(averagePerDay);

            var forecast = Enumerable.Range(1, 7)
                .Select(i => new WorkerDemandForecastDto
                {
                    Day = DateTime.UtcNow.AddDays(i).ToString("MMM dd"),
                    ExpectedWorkers = roundedAverage
                })
                .ToList();

            return forecast;
        }
    }
}
