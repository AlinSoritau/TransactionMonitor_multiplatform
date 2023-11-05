using Serilog;
using System.Text;
using TransactionMonitorMP.Mappers;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.Context
{
    internal static class AccountsContext
    {
        internal static List<Account> Accounts { get; private set; }

        internal static void Initialize()
        {
            Log.Logger.Debug("Initializing AccountsContext");
            Accounts = ReadExistingAccounts();
        }

        internal static void UpdateAccount(Account updatedAccount)
        {
            Log.Logger.Information($"Update account starting. Acount name: {updatedAccount.Name}");
            updatedAccount.Id ??= GetNextAccountId();
            
            var _account = Accounts.FirstOrDefault(a => a.Id.Equals(updatedAccount.Id));
            bool accountExists = false;

            if (_account != null)
            {
                Accounts.Remove(_account);
                accountExists = true;
            }
            _account = updatedAccount;
            Accounts.Add(_account);
            if (!accountExists)
            {
                var path = CreateAccountFile(updatedAccount);
            }
        }

        private static string CreateAccountFile(Account account)
        {
            var filePath = Path.Combine(ProgramSettings.AccountStorage, account.Name);

            try
            {
                // Create account file
                var accountFile = File.Create($"{filePath}.json");

                // Write account details to file
                byte[] bytes = Encoding.UTF8.GetBytes(Account.ToJsonString(account));
                accountFile.Write(bytes);
                accountFile.Close();
                accountFile.Dispose();
            }
            catch (Exception ex)
            {
                var exc = ex.ToString();
            }

            return filePath;
        }

        private static int GetNextAccountId()
        {
            try
            {
                return (int)Accounts.Select(a => a.Id).Max() + 1;
            }
            catch 
            {
                Log.Logger.Information("Could not retrive any account Id. Defaulting to '0'");
                return 0;
            }
        }

        private static List<Account> ReadExistingAccounts()
        {
            Log.Information($"Reading existing accounts form {ProgramSettings.AccountStorage}");
            var accounts = new List<Account>();

            var files = Directory.GetFiles(ProgramSettings.AccountStorage);

            foreach (var filePath in files)
            {
                if (!filePath.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                {
                    Log.Warning($"The file with path {filePath} is not a JSON type, but is present in the accounts folder. File will be skipped.");
                }
                else
                {
                    try
                    {
                        var account = Account.ParseAccountFromJson(File.ReadAllText(filePath, Encoding.UTF8));

                        // Remove next lines after example is no longer necessary
                        var example = "NO.,CATEGORY,AMOUNT,NOTE,WALLET,CURRENCY,DATE,EVENT,EXCLUDE REPORT\r\n,,,,,,,,\r\n,Personal care,-87.97,\"Gel de dus, sampon\",Cash,RON,09-10-23,No,FALSE\r\n,Home Improvement,-2499,Lavoar si masca,Cash,RON,08-10-23,No,FALSE\r\n,Restaurants,-80.99,Lidl,Cash,RON,07-10-23,No,FALSE\r\n,Restaurants,-12.15,Lidl,Cash,RON,07-10-23,No,FALSE\r\n,Salary,9401,,Cash,RON,06-10-23,No,FALSE\r\n,Games,-27.97,Patreon - Assetto Corsa mods,Cash,RON,06-10-23,No,FALSE";
                        var transactionsLKVP = CsvMapper.ReadValuesFromCsvString(example);
                        List<Transaction> transactions = new List<Transaction>();
                        var headers = transactionsLKVP.Select(h => h.Key);

                        var transactionsInCsv = transactionsLKVP.Select(v => v.Value);
                    }
                    catch (Exception e)
                    {
                        Log.Error($"Could not parse file {filePath}.\n{e.ToString}");
                    }
                }
            }

            return accounts;
        }
    }
}
