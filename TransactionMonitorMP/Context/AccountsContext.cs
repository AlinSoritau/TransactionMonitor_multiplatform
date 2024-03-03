using Serilog;
using System.Text;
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

        internal static void UpdateAccount(Account updatedAccount, bool sortTransactions = false)
        {
            Log.Logger.Debug($"Update account starting. Acount name: {updatedAccount.Name}");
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
                CreateAccountFile(updatedAccount);
            }
            else
            {
                if (sortTransactions)
                {
                    updatedAccount.Transactions = updatedAccount.Transactions.OrderBy(t => t.Date).ToList();
                }
                UpdateAccountFile(updatedAccount);
            }
        }

        private static void CreateAccountFile(Account account)
        {
            account.Path = Path.Combine(ProgramSettings.AccountStorageLocation, $"{account.Name}.json");

            try
            {
                Log.Logger.Information($"Creating account file JSON. Acount name: {account.Name}");
                // Create account file
                var accountFile = File.Create($"{account.Path}");

                // Write account details to file
                byte[] bytes = Encoding.UTF8.GetBytes(account.ToJsonString());
                accountFile.Write(bytes);
                accountFile.Close();
                accountFile.Dispose();
            }
            catch (Exception ex)
            {
                Log.Logger.Error($"Could not create account file: {ex.Message}", ex.StackTrace);
                throw;
            }
        }

        private static void UpdateAccountFile(Account account)
        {
            Log.Logger.Debug($"Updating account file JSON. Acount name: {account.Name}");

            // Overwrite account details to file
            File.WriteAllText(account.Path, account.ToJsonString());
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
            Log.Debug($"Reading existing accounts form {ProgramSettings.AccountStorageLocation}");
            var accounts = new List<Account>();

            var files = Directory.GetFiles(ProgramSettings.AccountStorageLocation);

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
                        account.Path = filePath;

                        accounts.Add(account);
                    }
                    catch (Exception e)
                    {
                        Log.Error($"Could not parse file {filePath}.\n{e.Message}", e.StackTrace);
                    }
                }
            }

            return accounts;
        }
    }
}
