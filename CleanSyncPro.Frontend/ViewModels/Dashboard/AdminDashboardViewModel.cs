using System;
using System.Collections.Generic;
// Remove direct backend model usage from the frontend viewmodel namespace
// using CleanSyncPro.Backend.Modules.AnalyticsMonitoring.Models;

namespace CleanSyncPro.Frontend.ViewModels.Dashboard
{
    public class AdminDashboardViewModel
    {
        public string AdminName { get; set; }

        // Basic summary metrics
        public int TotalBookings { get; set; }
        public int ActiveWorkers { get; set; }
        public int ActiveSessions { get; set; }
        public int DetectedAnomalies { get; set; }

        // Recent payments and system metrics lists (using ViewModels)
        public List<PaymentInfoViewModel> RecentPayments { get; set; } = new();
        public List<SystemMetricViewModel> SystemMetrics { get; set; } = new();

        // Operational KPIs
        public int TotalScheduledJobs { get; set; }      // Number of scheduled jobs
        public int WaitlistEntries { get; set; }         // Current waitlist queue size
        public int RealTimeActiveBookings { get; set; }  // Bookings currently in progress

        // Trend data for UI graphs
        public double BookingGrowthRate { get; set; }     // Percentage growth over last period
        public double WorkerUtilizationRate { get; set; } // Percentage of active workers
        public double AnomalyRate { get; set; }            // Percentage of flagged anomalies

        // Data for charts
        public List<string> BookingTrendLabels { get; set; } = new();
        public List<int> BookingTrendValues { get; set; } = new();

        public List<string> WorkerDemandLabels { get; set; } = new();
        public List<int> WorkerDemandValues { get; set; } = new();

        // List of KPI alerts (latest 5)
        public List<KpiAlertViewModel> KpiAlerts { get; set; } = new();
    }

    public class KpiAlertViewModel
    {
        public string KpiName { get; set; }
        public decimal Threshold { get; set; }
        public DateTime TriggeredAt { get; set; }
        public string Severity { get; set; }
        public string Details { get; set; }
    }
}
