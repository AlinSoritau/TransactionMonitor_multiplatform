using Newtonsoft.Json;
using Serilog;
using System.Globalization;

namespace TransactionMonitorMP.Models
{
    public class Transaction
    {
        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("amount")]
        public double Amount { get; set; }

        [JsonProperty("note")]
        public string Note { get; set; }

        [JsonProperty("date")]
        public DateTime Date { get; set; }

        [JsonProperty("id")]
        public long Id { get; internal set; }

        public string ToCsvFormat()
        {
            var amountStr = Amount.ToString().Replace(",", ".");
            return $"\"{Category}\",{amountStr},\"{Note}\",{Date},{Id}";
        }

        public Transaction() 
        {

        }

        /// <summary>
        /// Constructor used to edit transactions. Creates a copy of the transaction being edited.
        /// </summary>
        /// <param name="transactionToEdit">The original transaction that needs to be edited.</param>
        public Transaction(Transaction transactionToEdit)
        {
            Category = transactionToEdit.Category;
            Amount = transactionToEdit.Amount;
            Note = transactionToEdit.Note;
            Date = transactionToEdit.Date;
            Id = transactionToEdit.Id;
        }

        /// <summary>
        /// Constructor based on Dictionary.
        /// </summary>
        /// <param name="headersAndValues">Key is the header, Value is the value in the value cell, coresponding to the header.</param>
        public Transaction(Dictionary<string, string> headersAndValues)
        {
            foreach (var hv in headersAndValues)
            {
                try
                {
                    var property = typeof(Transaction).GetProperties().Single(p => p.Name.Equals(hv.Key, StringComparison.InvariantCultureIgnoreCase));
                    property.SetValue(this, ParsePropertyValue(hv.Key, hv.Value));
                }
                catch (InvalidOperationException)
                {
                    Log.Logger.Warning($"No property with name {hv.Key} exists in the Transaction class. Mapping for this row is skipped.");
                }
                catch (Exception ex)
                {
                    Log.Logger.Error($"Failed to add value for property '{hv}'\n{ex.Message}\n{ex.StackTrace}");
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
                    return double.Parse(value, new CultureInfo("en-uk"));
                case "DATE":
                    return DateTime.Parse(value);
                case "ID":
                    return long.Parse(value);
                default:
                    throw new ArgumentException($"Property '{propertyName}' does not exist in the Transaction class.");
            }
        }
    }
}
