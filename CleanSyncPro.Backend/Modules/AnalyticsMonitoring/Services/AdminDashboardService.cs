//using System.Threading.Tasks;
//using CleanSyncPro.Backend.Data;
//using CleanSyncPro.Backend.Modules.AdminDashboard.Services.Interfaces;
//using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.ViewModels;
//using Microsoft.EntityFrameworkCore;

//namespace CleanSyncPro.Backend.Modules.AdminDashboard.Services.Implementations
//{
//    public class AdminDashboardService : IAdminDashboardService
//    {
//        private readonly AppDbContext _db;

//        public AdminDashboardService(AppDbContext db)
//        {
//            _db = db;
//        }

//        public async Task<AdminDashboardViewModel> GetDashboardSummaryAsync()
//        {
//            return new AdminDashboardViewModel
//            {
//                TotalBookings = await _db.Bookings.CountAsync(),
//                ActiveSessions = await _db.Users.CountAsync(), // Count all users if no IsActive flag
//                ScheduledJobs = await _db.JobAssignments.CountAsync(),
//                WaitlistCount = await _db.WaitlistEntries.CountAsync(),
//                ActiveBookings = await _db.Bookings.CountAsync(b => b.Status != "Cancelled"),
//                DetectedAnomalies = await _db.SystemMetrics.CountAsync() // Count all system metrics
//            };
//        }
//    }
//}
