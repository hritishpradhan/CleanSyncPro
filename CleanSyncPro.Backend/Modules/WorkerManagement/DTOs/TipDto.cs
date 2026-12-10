using System;

namespace CleanSyncPro.Backend.Modules.WorkerManagement.DTOs
{
    public class TipDto
    {
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateReceived { get; set; }
        public string? FromCustomer { get; set; }
    }
}