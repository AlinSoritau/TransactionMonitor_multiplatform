using Newtonsoft.Json;
using System.Text;
using TransactionMonitorMP.Mappers;

namespace TransactionMonitorMP.Models
{
    public class Account
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("id")]
        public int? Id { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonIgnore]
        private List<Transaction> Transactions { get; set; }

        [JsonProperty("transactionsCsv")]
        private string TransactionsCsvFormated {  get; set; }

        [JsonIgnore]
        public string Path { get; set; }

        [JsonProperty("total")]
        public double Total { get; internal set; }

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
            Transactions.Add(transaction);
            Total += transaction.Amount;
        }

        public static string ToJsonString(Account account)
        {
            account.TransactionsCsvFormated = ConvertTransactionsToCsvFormat(account.Transactions);
            return JsonConvert.SerializeObject(account);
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
