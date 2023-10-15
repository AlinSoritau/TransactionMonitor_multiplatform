using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.Context
{
    internal static class AccountsContext
    {
        private static List<Account> Accounts { get; set; }

        internal static void Initialize()
        {
            Accounts = new List<Account>();
        }

        internal static void UpdateAccount(Account updatedAccount)
        {
            updatedAccount.Id ??= GetNextAccountId();
            
            var _account = Accounts.FirstOrDefault(a => a.Id.Equals(updatedAccount.Id));

            if (_account != null)
            {
                Accounts.Remove(_account);
            }
            _account = updatedAccount;
            Accounts.Add(_account);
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
