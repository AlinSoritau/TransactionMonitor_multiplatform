namespace TransactionMonitorMP.Models
{
    public class Transaction
    {
        public string Category { get; set; }
        public double Amount { get; set; }
        public string Note { get; set; }
        public string Currency { get; set; }
        public DateTime Date { get; set; }

        public string ToCsvFormat()
        {
            return $"{Category},{Amount},{Note},{Currency},{Date}";
        }
    }
}
