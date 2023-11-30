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
}