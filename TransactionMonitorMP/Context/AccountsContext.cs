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

        internal static void UpdateAccount(Account account)
        {
            var _account = Accounts.FirstOrDefault(a => a.Id.Equals(account.Id));
            if (_account != null)
            {
                Accounts.Remove(_account);
                Accounts.Add(account);
            }
        }
    }
}
