using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.Pages;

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
		// TODO add implementation
		throw new NotImplementedException();
    }
}