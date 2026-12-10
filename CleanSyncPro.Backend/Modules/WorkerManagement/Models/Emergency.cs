// In /Models/Emergency.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.Models
{
    public class Emergency
    {
        [Key] // This is the unique primary key for the emergency itself.
        public int LogId { get; set; }

        // This is now just a regular property and a foreign key.
        public int WorkerId { get; set; }

        public string IssueType { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }

        // This defines the relationship to the Worker table.
        [ForeignKey("WorkerId")]
        public Worker Worker { get; set; }
    }
}