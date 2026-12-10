using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using Microsoft.AspNetCore.SignalR;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.RealTime
{
    public class KpiAlertBroadcaster
    {
        private readonly IHubContext<AnalyticsHub> _hubContext;

        public KpiAlertBroadcaster(IHubContext<AnalyticsHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendAlertAsync(string message)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveAlert", message);
        }

        public async Task SendKpiAlertAsync(KpiAlert alert)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveKpiAlert", alert);
        }

        public async Task SendWorkerJobAcceptanceRateAsync(object data)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveWorkerJobAcceptanceRate", data);
        }

        public async Task SendKpiUpdateAsync(string kpiName, object data)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveKpiUpdate", new { KpiName = kpiName, Data = data });
        }

        public async Task SendDashboardUpdateAsync(object dashboardData)
        {
            await _hubContext.Clients.All.SendAsync("ReceiveDashboardUpdate", dashboardData);
        }
    }
}
