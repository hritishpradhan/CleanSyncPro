using Microsoft.AspNetCore.Mvc;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.RealTime;
using CleanSyncPro.Backend.Data;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _service;
        private readonly AppDbContext _context;
        private readonly KpiAlertBroadcaster _broadcaster;

        public AnalyticsController(IAnalyticsService service, AppDbContext context, KpiAlertBroadcaster broadcaster)
        {
            _service = service;
            _context = context;
            _broadcaster = broadcaster;
        }

       

        [HttpGet("kpi-alerts")]
        public ActionResult<IEnumerable<KpiAlert>> GetAlerts()
        {
            return Ok(_service.GetActiveKpiAlerts());
        }

        [HttpGet("dashboard-summary")]
        public ActionResult<object> GetDashboardSummary()
        {
            var totalUsers = _context.Users.Count();
            var totalBookings = _context.Bookings.Count();

            var oneMonthAgo = DateTime.Now.AddMonths(-1);
            var bookingsLastMonth = _context.Bookings.Count(b => b.ScheduledDateTime >= oneMonthAgo);
            var bookingsBeforeLastMonth = _context.Bookings.Count(b => b.ScheduledDateTime < oneMonthAgo);

            var monthlyGrowth = bookingsBeforeLastMonth > 0
                ? ((double)(bookingsLastMonth - bookingsBeforeLastMonth) / bookingsBeforeLastMonth) * 100
                : (bookingsLastMonth > 0 ? 100.0 : 0.0);

            var summary = new
            {
                TotalUsers = totalUsers,
                TotalBookings = totalBookings,
                MonthlyGrowth = Math.Round(monthlyGrowth, 2),
                // In GetDashboardSummary()
                ActiveSessions = _context.Sessions.Count(s => s.ExpiresAt > DateTime.UtcNow),
                DetectedAnomalies = _context.KpiAlerts.Count(a => a.Severity == "Critical" && a.ResolvedAt == null)
            };

            return Ok(summary);
        }

        

        [HttpGet("booking-trend")]
        public async Task<ActionResult<object>> GetBookingTrend()
        {
            
            var endDate = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(1);
            var startDate = endDate.AddMonths(-12);

            var bookings = await _context.Bookings
                .Where(b => b.ScheduledDateTime.HasValue &&
                            b.ScheduledDateTime.Value >= startDate &&
                            b.ScheduledDateTime.Value < endDate)
                .Select(b => b.ScheduledDateTime.Value)
                .ToListAsync();
            var grouped = bookings
                .GroupBy(d => new DateTime(d.Year, d.Month, 1))
                .ToDictionary(g => g.Key, g => g.Count());

            var labels = new List<string>();
            var data = new List<int>();

            for (int i = 0; i < 12; i++)
            {
                var month = startDate.AddMonths(i);
                labels.Add(month.ToString("MMM yyyy"));
                data.Add(grouped.TryGetValue(month, out var count) ? count : 0);
            }

            return Ok(new { Labels = labels, Data = data });
        }


        [HttpGet("worker-demand-forecast")]
        public async Task<ActionResult<object>> GetWorkerDemandForecast()
        {
            var forecast = await _service.GetWorkerDemandForecastAsync();
            var labels = forecast.Select(f => f.Day).ToArray();
            var data = forecast.Select(f => f.ExpectedWorkers).ToArray();
            return Ok(new { Labels = labels, Data = data });
        }

        [HttpGet("worker-job-acceptance-rate")]
        public async Task<ActionResult<object>> GetWorkerJobAcceptanceRate()
        {
            try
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

                // Check if we need to trigger an alert (threshold: below 70%)
                const double alertThreshold = 70.0;
                var shouldAlert = roundedRate < alertThreshold;

                if (shouldAlert)
                {
                    // Check if alert already exists for today
                    var today = DateTime.Today;
                    var existingAlert = await _context.KpiAlerts
                        .Where(a => a.KpiName == "Worker Job Acceptance Rate" &&
                               a.TriggeredAt.Date == today &&
                               a.ResolvedAt == null)
                        .FirstOrDefaultAsync();

                    if (existingAlert == null)
                    {
                        // Create new KPI alert
                        var newAlert = new KpiAlert
                        {
                            KpiName = "Worker Job Acceptance Rate",
                            Threshold = (decimal)alertThreshold,
                            TriggeredAt = DateTime.Now,
                            Severity = roundedRate < 50 ? "Critical" : "Warning",
                            Details = $"Worker job acceptance rate has dropped to {roundedRate}%, which is below the threshold of {alertThreshold}%. Total jobs offered: {totalJobsOffered}, Accepted: {acceptedJobs}"
                        };

                        _context.KpiAlerts.Add(newAlert);
                        await _context.SaveChangesAsync();

                        // Broadcast the new alert in real-time
                        await _broadcaster.SendKpiAlertAsync(newAlert);
                    }
                }

                var responseData = new
                {
                    AcceptanceRate = roundedRate,
                    TotalJobsOffered = totalJobsOffered,
                    AcceptedJobs = acceptedJobs,
                    IsAlertTriggered = shouldAlert,
                    Threshold = alertThreshold,
                    Period = "Last 30 days",
                    LastUpdated = DateTime.Now
                };

                // Broadcast real-time update to all connected clients
                await _broadcaster.SendWorkerJobAcceptanceRateAsync(responseData);

                return Ok(responseData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Failed to calculate worker job acceptance rate", details = ex.Message });
            }
        }
    }
}
