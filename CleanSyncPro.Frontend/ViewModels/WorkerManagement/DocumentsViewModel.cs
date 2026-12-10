using CleanSyncPro.Backend.Modules.WorkerManagement.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class DocumentsViewModel
    {
        public int DocumentId { get; set; }
        public int WorkerId { get; set; }
        public string Type { get; set; }
        public string FilePath { get; set; }
        public string? Classification { get; set; }
        public bool IsValidated { get; set; }
        
        public DateTime UploadedAt { get; set; }
    }
}
