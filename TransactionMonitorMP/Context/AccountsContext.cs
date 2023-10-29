using System.Text;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.Context
{
    internal static class AccountsContext
    {
        internal static List<Account> Accounts { get; private set; }

        internal static void Initialize()
        {
            Accounts = new List<Account>();
        }

        internal static void UpdateAccount(Account updatedAccount)
        {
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
                var accountFile = File.Create(filePath);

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
                return 0;
            }
        }
    }
}
