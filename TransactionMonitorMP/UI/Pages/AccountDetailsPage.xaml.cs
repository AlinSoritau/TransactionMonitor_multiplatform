using Serilog;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.Pages;

public partial class AccountDetailsPage : ContentPage
{
	public Account Account { get; set; }

	public AccountDetailsPage(Account account)
	{
        try
        {
            Account = account;
            BindingContext = this;
            InitializeComponent();
            var source = SelectLatestTransactions();
            listView_transactions.ItemsSource = source;
            label_transactionCount.Text = $"Number of transactions: {Account.Transactions.Count}";
        }
        catch (Exception ex)
        {
            Log.Logger.Error($"Error when trying to display account details for: {Account.Name}, {ex}", ex.StackTrace);
        }
	}

    private void On_btn_add_transaction_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new AddTransactionPage(Account));
    }

    private void On_btn_export_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ExportAccountPage(Account));
    }

    private void On_btn_import_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ImportIntoAccountPage(Account));
    }

    private List<Transaction> SelectLatestTransactions()
    {
        if (Account.Transactions.Count < 1)
        {
            return new List<Transaction>();
        }

        var lastTransaction = Account.Transactions.LastOrDefault();
        return Account.Transactions.Where(t => t.Date.Equals(lastTransaction.Date)).ToList();
    }
}