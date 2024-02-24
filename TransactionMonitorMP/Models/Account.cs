using Newtonsoft.Json;
using System.Text;
using TransactionMonitorMP.Mappers;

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

        [JsonIgnore]
        private List<Transaction> Transactions { get; set; }

        [JsonProperty("transactionsCsv")]
        internal string TransactionsCsvFormated {  get; set; }

        [JsonIgnore]
        public string Path { get; set; }

        [JsonProperty("total")]
        public double Total { get; internal set; }

        //TODO add categories list
        //TODO add notes list

        public Account()
        {
            Transactions = new List<Transaction>();
        }

        private static string ConvertTransactionsToCsvFormat(List<Transaction> transactions)
        {
            var csvBuilder = new StringBuilder();

            // Headers
            var headers = typeof(Transaction).GetProperties().Select(p => p.Name);
            foreach (var header in headers)
            {
                csvBuilder.Append(header).Append(",");
            }
            csvBuilder.Remove(csvBuilder.Length-1, 1);
            csvBuilder.Append("\r\n");

            // Actual transactions
            foreach (var transaction in transactions)
            {
                csvBuilder.Append(transaction.ToCsvFormat()).Append("\r\n");
            }

            return csvBuilder.ToString();
        }

        public void AddTransaction(Transaction transaction)
        {
            transaction.Id = NextTransactionId;
            NextTransactionId++;
            Transactions.Add(transaction);
            TransactionsCsvFormated = ConvertTransactionsToCsvFormat(Transactions);
            Total += transaction.Amount;
        }

        public string ToJsonString()
        {
            TransactionsCsvFormated = ConvertTransactionsToCsvFormat(Transactions);
            return JsonConvert.SerializeObject(this);
        }

        public static Account ParseAccountFromJson(string jsonString)
        {
            var account = JsonConvert.DeserializeObject<Account>(jsonString);
            var transactionsInCsv = CsvMapper.ReadValuesFromCsvString(account.TransactionsCsvFormated);

            foreach (var transactionKVP in transactionsInCsv)
            {
                account.Transactions.Add(new Transaction(transactionKVP));
            }

            return account;
        }
    }
}
