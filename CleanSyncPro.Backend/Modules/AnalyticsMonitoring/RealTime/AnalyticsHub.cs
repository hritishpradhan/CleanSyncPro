using Microsoft.AspNetCore.SignalR;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.RealTime
{
    public class AnalyticsHub : Hub
    {
        public async Task BroadcastAlert(string message)
        {
            await Clients.All.SendAsync("ReceiveAlert", message);
        }

        public async Task BroadcastKpiUpdate(object kpiData)
        {
            await Clients.All.SendAsync("ReceiveKpiUpdate", kpiData);
        }

        public async Task BroadcastWorkerJobAcceptanceRate(object data)
        {
            await Clients.All.SendAsync("ReceiveWorkerJobAcceptanceRate", data);
        }

        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }
    }
}
