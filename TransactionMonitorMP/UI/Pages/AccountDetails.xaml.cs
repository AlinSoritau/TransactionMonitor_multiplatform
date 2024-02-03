using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.Pages;

public partial class AccountDetails : ContentPage
{
	public Account Account { get; set; }

	public AccountDetails(Account account)
	{
        Account = account;
		BindingContext = this;
		InitializeComponent();
	}

    private void On_btn_add_transaction_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new AddTransactionPage(Account));
    }
}