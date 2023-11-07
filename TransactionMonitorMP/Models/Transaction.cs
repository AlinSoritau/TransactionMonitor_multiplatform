using Serilog;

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
        public Transaction(Dictionary<string, string> headersAndValues)
        {
            foreach (var hv in headersAndValues)
            {
                try
                {
                    var property = typeof(Transaction).GetProperties().Single(p => p.Name.Equals(hv.Key, StringComparison.InvariantCultureIgnoreCase));
                    // TODO add parsing depending on property type
                    property.SetValue(this, hv.Value);
                }
                catch (InvalidOperationException)
                {
                    Log.Logger.Warning($"No property with name {hv.Key} exists in the Transaction class. Mapping for this row is skipped.");
                }
                catch (Exception ex)
                {
                    Log.Logger.Error($"Failed to add value for property '{hv}'\n{ex}");
                }
            }
        }
    }
}
