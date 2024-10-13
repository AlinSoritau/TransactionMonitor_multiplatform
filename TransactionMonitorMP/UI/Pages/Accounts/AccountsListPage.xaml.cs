using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.Pages.Accounts;

public partial class AccountsListPage : ContentPage
{
	public AccountsListPage()
	{
		InitializeComponent();

        if (AccountsContext.Accounts.Count == 0)
        {
            noAccounts_label.IsVisible = true;
        }
	}

    private void btn_addAccount_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new AddAccountPage());
    }

    private void loadAccountDetailsPage(object sender, ItemTappedEventArgs e)
    {
        Navigation.PushAsync(new AccountDetailsPage(e.Item as Account));
    }
}