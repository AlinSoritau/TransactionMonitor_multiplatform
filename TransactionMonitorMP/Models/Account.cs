namespace TransactionMonitorMP.Models
{
    internal class Account
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<Transaction> Transactions { get; set; }
        protected string Path { get; private set; }
        public double Total { get; internal set; }
    }
}
