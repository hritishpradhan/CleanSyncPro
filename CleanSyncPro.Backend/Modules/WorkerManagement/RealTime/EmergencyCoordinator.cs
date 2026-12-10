namespace CleanSyncPro.Backend.Modules.WorkerManagement.Quality
{
    public class EmergencyCoordinator
    {
        public void TriggerEmergencyAlert(int workerId, string issueType, string location)
        {
            Console.WriteLine($"🚨 Emergency Alert for Worker {workerId}: {issueType} at {location}");
            // Add logic for SMS/Push/Email or contact nearest supervisor
        }

        public string GetEmergencyProtocol(string issueType)
        {
            return issueType switch
            {
                "Medical" => "Notify medical team and alert nearby workers",
                "Accident" => "Call emergency services and log GPS",
                "Security" => "Contact security personnel immediately",
                _ => "Follow general emergency protocol"
            };
        }
    }
}
