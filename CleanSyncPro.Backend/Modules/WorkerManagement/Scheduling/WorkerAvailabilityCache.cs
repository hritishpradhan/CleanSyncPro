using System.Collections.Concurrent;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Scheduling
{
    public class WorkerAvailabilityCache
    {
        private static readonly ConcurrentDictionary<int, WorkerAvailability> _availabilityCache = new();

        public void UpdateAvailability(int workerId, WorkerAvailability availability)
        {
            _availabilityCache[workerId] = availability;
        }

        public WorkerAvailability? GetAvailability(int workerId)
        {
            _availabilityCache.TryGetValue(workerId, out var availability);
            return availability;
        }
    }

    public class WorkerAvailability
    {
        public bool IsAvailable { get; set; }
        public DateTime AvailableFrom { get; set; }
        public DateTime AvailableUntil { get; set; }
    }
}

