namespace CleanSyncPro.Frontend.ViewModels.Dashboard
{
    public class PaymentInfoViewModel
    {
        public string InvoiceNumber { get; set; }
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }
    }
}
