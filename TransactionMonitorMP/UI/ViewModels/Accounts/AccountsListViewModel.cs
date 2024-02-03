using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.ViewModels.Accounts
{
    public class AccountsListViewModel : BindableObject
    {
        public static readonly BindableProperty AccountsProperty =
        BindableProperty.Create(nameof(Accounts), typeof(List<Account>), typeof(AccountsListViewModel), AccountsContext.Accounts);

        public List<Account> Accounts
        {
            get => (List<Account>)GetValue(AccountsProperty);
            set => SetValue(AccountsProperty, value);
        }
    }
}
