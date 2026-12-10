namespace CleanSyncPro.Backend.Modules.WorkerManagement.Quality
{
    public class GpsTracker
    {
        private readonly Dictionary<int, (double Latitude, double Longitude)> _workerLocations = new();

        public void UpdateLocation(int workerId, double latitude, double longitude)
        {
            _workerLocations[workerId] = (latitude, longitude);
            Console.WriteLine($"Worker {workerId} location updated: ({latitude}, {longitude})");
        }

        public (double Latitude, double Longitude)? GetLocation(int workerId)
        {
            if (_workerLocations.TryGetValue(workerId, out var location))
                return location;

            return null;
        }
    }
}
