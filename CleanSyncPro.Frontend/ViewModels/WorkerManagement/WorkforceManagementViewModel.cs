using CleanSyncPro.Backend.Modules.WorkerManagement.DTOs;
using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using System.ComponentModel.DataAnnotations;

namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class WorkforceManagementViewModel
    {
        public int ManagementId { get; set; }

        [Display(Name = "Worker ID")]
        public int WorkerId { get; set; }

        [Display(Name = "Capacity")]
        public int Capacity { get; set; }

        // Optional display info
        public string? WorkerName { get; set; }
        public List<WorkforceManagement> Allocations { get; set; } = new();
        public SkillAssignmentRequest Assignment { get; set; } = new();
    }
}
