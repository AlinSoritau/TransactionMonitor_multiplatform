using Serilog;

namespace TransactionMonitorMP.Models
{
    public class Transaction
    {
        public string Category { get; set; }
        public double Amount { get; set; }
        public string Note { get; set; }
        public DateTime Date { get; set; }

        public string ToCsvFormat()
        {
            return $"{Category},{Amount},{Note},{Date}";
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
                    property.SetValue(this, ParsePropertyValue(hv.Key, hv.Value));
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

        private object ParsePropertyValue(string propertyName, string value)
        {
            switch (propertyName.ToUpper())
            {
                case "CATEGORY":
                case "NOTE":
                    return value;
                case "AMOUNT":
                    return double.Parse(value);
                case "DATE":
                    return DateTime.Parse(value);
                default:
                    throw new ArgumentException($"Property '{propertyName}' does not exist in the Transaction class.");
            }
        }
    }
}
