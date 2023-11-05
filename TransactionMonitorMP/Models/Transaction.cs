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

        public Transaction() 
        {
        }

        /// <summary>
        /// Constructor based on KeyValuePair.
        /// </summary>
        /// <param name="pairsExtractedFromCsv">Key is the header, Value is the value in the value cell, coresponding to the header.</param>
        public Transaction(List<KeyValuePair<string, string>> transactionKVP)
        {
            foreach (var kvp in transactionKVP)
            {
                var property = typeof(Transaction).GetProperties().SingleOrDefault(p => p.Name.Equals(kvp.Key));
                if (property != null)
                {
                    property.SetValue(this, kvp.Value);
                }
            }
        }
    }
}
