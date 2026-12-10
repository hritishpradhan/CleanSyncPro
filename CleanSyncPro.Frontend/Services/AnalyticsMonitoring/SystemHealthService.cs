using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace CleanSyncPro.Frontend.Services.AnalyticsMonitoring
{
    public class SystemHealthService : ISystemHealthService
    {
        private readonly HttpClient _httpClient;

        public SystemHealthService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            var baseUrl = configuration["BackendApi:BaseUrl"] ?? "https://localhost:7287";
            _httpClient.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
        }

        public Task<long> GetBackendResponseTimeAsync()
            => _httpClient.GetFromJsonAsync<long>("api/SystemHealth/response-time");

        public Task<int> GetWorkersNeededThisMonthAsync()
            => _httpClient.GetFromJsonAsync<int>("api/SystemHealth/workers-needed");
    }
}
