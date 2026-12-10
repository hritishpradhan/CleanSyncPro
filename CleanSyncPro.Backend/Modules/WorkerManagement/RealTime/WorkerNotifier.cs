namespace CleanSyncPro.Backend.Modules.WorkerManagement.Quality
{
    public class WorkerNotifier
    {
        public void SendNotification(int workerId, string message)
        {
            // Simulate sending a notification
            Console.WriteLine($"Notification to Worker {workerId}: {message}");
        }

        public void SendBulkNotifications(List<int> workerIds, string message)
        {
            foreach (var id in workerIds)
            {
                SendNotification(id, message);
            }
        }
    }
}
