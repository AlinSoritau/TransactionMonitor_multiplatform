using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.Pages;

public partial class AccountDetailsPage : ContentPage
{
	public Account Account { get; set; }

	public AccountDetailsPage(Account account)
	{
        Account = account;
		BindingContext = this;
		InitializeComponent();
        label_transactionCount.Text = $"Number of transactions: {Account.Transactions.Count}";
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
}