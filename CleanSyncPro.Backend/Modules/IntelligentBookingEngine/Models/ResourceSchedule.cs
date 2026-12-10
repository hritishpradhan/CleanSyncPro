using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;

public class ResourceSchedule
{
    public int Id { get; set; }

    [ForeignKey("WorkerId")]
    public int WorkerId { get; set; } // 🔗 Foreign key to Worker

    public string ResourceName { get; set; }

    public DateTime AvailableFrom { get; set; }
    public DateTime AvailableTo { get; set; }

    public bool IsOverflowSlot { get; set; }

    public string Region { get; set; }

    public string ServiceType { get; set; }

    public Worker Worker { get; set; } // Navigation property

}
