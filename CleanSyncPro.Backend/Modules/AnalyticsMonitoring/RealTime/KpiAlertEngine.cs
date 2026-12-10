using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanSyncPro.Backend.Modules.AnalyticsMonitoring.RealTime
{
    public class KpiAlertEngine
    {
        // Thresholds for different KPI metrics
        private readonly Dictionary<string, decimal> _thresholds = new()
        {
            { "CPU", 80 },
            { "Memory", 75 },
            { "Disk", 90 }
        };

        public Task<KpiAlert?> EvaluateAsync(SystemMetric metric)
        {
            if (metric == null || string.IsNullOrWhiteSpace(metric.MetricType))
                return Task.FromResult<KpiAlert?>(null);

            if (_thresholds.TryGetValue(metric.MetricType.ToUpper(), out var threshold) && metric.Value > threshold)

            {
                return Task.FromResult<KpiAlert?>(new KpiAlert
                {
                    KpiName = metric.MetricType,
                    Threshold = threshold,
                    TriggeredAt = DateTime.UtcNow,
                    Severity = "High",
                    Details = $"Threshold exceeded: {metric.Value}"
                });
            }

            return Task.FromResult<KpiAlert?>(null);
        }

        // Optional: Severity grading logic
        private string GetSeverity(decimal value, decimal threshold)
        {
            var percentage = (value / threshold) * 100;

            return percentage switch
            {
                >= 130 => "Critical",
                >= 115 => "High",
                >= 100 => "Moderate",
                _ => "Low"
            };
        }
    }
}
