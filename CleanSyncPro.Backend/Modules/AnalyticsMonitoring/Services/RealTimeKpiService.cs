using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.RealTime;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using Microsoft.EntityFrameworkCore;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services
{
    public class RealTimeKpiService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<RealTimeKpiService> _logger;
        private readonly KpiAlertBroadcaster _broadcaster;

        public RealTimeKpiService(
            IServiceProvider serviceProvider,
            ILogger<RealTimeKpiService> logger,
            KpiAlertBroadcaster broadcaster)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _broadcaster = broadcaster;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Real-time KPI Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await MonitorWorkerJobAcceptanceRate();
                    await MonitorKpiAlerts();

                    // Wait for 30 seconds before next check
                    await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in Real-time KPI Service");
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
            }
        }

        private async Task MonitorWorkerJobAcceptanceRate()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            try
            {
                // Calculate job acceptance rate for the last 30 days
                var thirtyDaysAgo = DateTime.Now.AddDays(-30);

                var totalJobsOffered = await context.JobAssignments
                    .Where(ja => ja.ScheduledStartTime >= thirtyDaysAgo)
                    .CountAsync();

                var acceptedJobs = await context.JobAssignments
                    .Where(ja => ja.ScheduledStartTime >= thirtyDaysAgo && ja.Booking != null)
                    .CountAsync();

                var acceptanceRate = totalJobsOffered > 0 ? (double)acceptedJobs / totalJobsOffered * 100 : 0;
                var roundedRate = Math.Round(acceptanceRate, 2);

                var data = new
                {
                    AcceptanceRate = roundedRate,
                    TotalJobsOffered = totalJobsOffered,
                    AcceptedJobs = acceptedJobs,
                    Threshold = 70.0,
                    Period = "Last 30 days",
                    LastUpdated = DateTime.Now
                };

                // Broadcast the real-time update
                await _broadcaster.SendWorkerJobAcceptanceRateAsync(data);

                // Check if we need to trigger an alert
                const double alertThreshold = 70.0;
                if (roundedRate < alertThreshold)
                {
                    var today = DateTime.Today;
                    var existingAlert = await context.KpiAlerts
                        .Where(a => a.KpiName == "Worker Job Acceptance Rate" &&
                               a.TriggeredAt.Date == today &&
                               a.ResolvedAt == null)
                        .FirstOrDefaultAsync();

                    if (existingAlert == null)
                    {
                        var newAlert = new KpiAlert
                        {
                            KpiName = "Worker Job Acceptance Rate",
                            Threshold = (decimal)alertThreshold,
                            TriggeredAt = DateTime.Now,
                            Severity = roundedRate < 50 ? "Critical" : "Warning",
                            Details = $"Worker job acceptance rate has dropped to {roundedRate}%, which is below the threshold of {alertThreshold}%. Total jobs offered: {totalJobsOffered}, Accepted: {acceptedJobs}"
                        };

                        context.KpiAlerts.Add(newAlert);
                        await context.SaveChangesAsync();

                        // Broadcast the new alert in real-time
                        await _broadcaster.SendKpiAlertAsync(newAlert);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error monitoring Worker Job Acceptance Rate");
            }
        }

        private async Task MonitorKpiAlerts()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            try
            {
                var activeAlerts = await context.KpiAlerts
                    .Where(a => a.ResolvedAt == null)
                    .OrderByDescending(a => a.TriggeredAt)
                    .Take(5)
                    .ToListAsync();

                // Broadcast active alerts
                await _broadcaster.SendKpiUpdateAsync("ActiveAlerts", activeAlerts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error monitoring KPI alerts");
            }
        }
    }
}
