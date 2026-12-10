using CleanSyncPro.Backend.Data;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces;
using System.Diagnostics;
using System.Linq;
namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Implementations
{
    public class SystemHealthService : ISystemHealthService
    {
        private readonly AppDbContext _context;

        public SystemHealthService(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<SystemMetricDto> GetMetrics()
        {
            return _context.SystemMetrics.Select(m => new SystemMetricDto
            {
                MetricId = m.MetricId,
                MetricType = m.MetricType,
                Value = m.Value,
                Timestamp = m.Timestamp
            }).ToList();
        }


        public long GetBackendResponseTime()
        {
            var stopwatch = Stopwatch.StartNew();
            GetMetrics();
            stopwatch.Stop();
            return stopwatch.ElapsedMilliseconds;
        }

        public int GetWorkersNeededThisMonth()
        {
            var now = DateTime.UtcNow;
            var bookingsThisMonth = _context.Bookings
                .Where(b => b.ScheduledDateTime.HasValue &&
                            b.ScheduledDateTime.Value.Year == now.Year &&
                            b.ScheduledDateTime.Value.Month == now.Month)
                .Count();

            const int jobsPerWorker = 10; // assume each worker can handle 10 jobs per month
            return (int)Math.Ceiling(bookingsThisMonth / (double)jobsPerWorker);
        }

        public string GetSlaAlert()
        {
            return "A certified worker will be assigned to every new booking within 30 minutes of payment confirmation.";
        }
    }
}
