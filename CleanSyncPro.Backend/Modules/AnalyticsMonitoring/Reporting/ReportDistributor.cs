using System.Threading.Tasks;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Reporting
{
    public class ReportDistributor
    {
        private readonly Scheduler _scheduler;
        private readonly DashboardSharer _sharer;

        public ReportDistributor()
        {
            _scheduler = new Scheduler();
            _sharer = new DashboardSharer();
        }

        public async Task<ScheduledReport> ScheduleAndDistributeAsync(Report report, string frequency, string recipients, int id)
        {
            var scheduled = await _scheduler.ScheduleAsync(report);
            await _sharer.GenerateShareLinkAsync(scheduled.Title);

            return new ScheduledReport
            {
                Id = id,
                ReportName = scheduled.Title,
                Frequency = frequency,
                Recipients = recipients,
                NextRun = scheduled.CreatedAt,
                Status = "Scheduled"
            };
        }
    }
}
