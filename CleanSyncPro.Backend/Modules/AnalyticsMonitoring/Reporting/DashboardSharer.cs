using System;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Reporting
{
    public class DashboardSharer
    {
   
        public Task<string> GenerateShareLinkAsync(string chartName)
        {
            var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');

            var encoded = Uri.EscapeDataString(chartName);
            var url = $"https://dashboard.cleansync.example/share/{encoded}?token={token}";
            return Task.FromResult(url);
        }
    }
}
