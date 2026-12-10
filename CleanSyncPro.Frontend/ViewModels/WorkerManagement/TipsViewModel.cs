namespace CleanSyncPro.Frontend.ViewModels.WorkerManagement
{
    public class TipsViewModel
    {
        public int Id { get; set; }
        public int WorkerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateReceived { get; set; }
        public string? FromCustomer { get; set; }
    }
}
