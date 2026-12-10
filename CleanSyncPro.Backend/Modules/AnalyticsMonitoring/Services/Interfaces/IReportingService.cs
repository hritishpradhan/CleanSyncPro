using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.DTOs;
using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Services.Interfaces
{
    public interface IReportingService
    {
        IEnumerable<Report> GetReports();
        Report GenerateReport(ReportQueryDto query);
        Task<IEnumerable<MonthlyBookingDto>> GetBookingsPerMonthAsync();
        Task<ScheduledReport> DistributeScheduledReportAsync(Report report, string frequency, string recipients);
        Task<byte[]> GenerateReportPdfAsync(DateTime fromDate, DateTime toDate);
        Task<string> GenerateShareLinkAsync(string chartName);
    }
}
