using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.ViewModels.Accounts
{
    public class TransactionsListViewModel : BindableObject
    {
        public static readonly BindableProperty TransactionsProperty =
            BindableProperty.Create(nameof(Transactions), typeof(List<Transaction>), typeof(TransactionsListViewModel), default(List<Transaction>));

        public static readonly BindableProperty AccountProperty =
            BindableProperty.Create(nameof(CurrentAccount), typeof(Account), typeof(TransactionsListViewModel));

        public List<Transaction> Transactions
        {
            get => (List<Transaction>)GetValue(TransactionsProperty);
            set => SetValue(TransactionsProperty, value);
        }

        public Account CurrentAccount
        {
            get => (Account)GetValue(AccountProperty);
            set => SetValue(AccountProperty, value);
        }
    }
}
