using Newtonsoft.Json;

namespace TransactionMonitorMP.Models
{
    public class Account
    {
        [JsonProperty("nextId")]
        private long NextTransactionId { get; set; } = 0;

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("id")]
        public int? Id { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("transactions")]
        internal List<Transaction> Transactions { get; set; }

        [JsonIgnore]
        public string Path { get; set; }

        [JsonProperty("total")]
        public double Total { get; internal set; }

        // TODO add logic to manage categories
        [JsonProperty("categories")]
        internal List<string> Categories { get; set; } = new List<string>();

        // TODO add logic to manage notes
        // TODO tie notes to a specific category, to reduce time it takes to search for a note
        [JsonProperty("notes")]
        internal List<string> Notes { get; set; } = new List<string>();

        public Account()
        {
            Transactions = new List<Transaction>();
        }

        /// <summary>
        /// Adds a transaction to the account. Aditionally, the Category and Note will be added to the list if they do not exist yet.
        /// </summary>
        /// <param name="transaction">The transaction to be added.</param>
        public void AddTransaction(Transaction transaction)
        {
            if (string.IsNullOrWhiteSpace(transaction.Category))
            {
                return;
            }
            
            // Add category if not already in list
            if (!Categories.Any(s => s.Equals(transaction.Category, StringComparison.InvariantCulture)))
            {
                Categories.Add(transaction.Category);
            }

            // Add note if not already in list
            if (!string.IsNullOrWhiteSpace(transaction.Note) && !Notes.Any(s => s.Equals(transaction.Note, StringComparison.InvariantCulture)))
            {
                Notes.Add(transaction.Note);
            }

            transaction.Id = NextTransactionId;
            NextTransactionId++;
            Transactions.Add(transaction);
            Total += transaction.Amount;
        }

        /// <summary>
        /// Converts the current account to a JSON string.
        /// </summary>
        /// <returns></returns>
        public string ToJsonString()
        {
            return JsonConvert.SerializeObject(this);
        }

        /// <summary>
        /// Parses a string to account object.
        /// </summary>
        /// <param name="jsonString">The string to be parsed.</param>
        /// <returns></returns>
        public static Account ParseAccountFromJson(string jsonString)
        {
            return JsonConvert.DeserializeObject<Account>(jsonString);
            
        }
    }
}
