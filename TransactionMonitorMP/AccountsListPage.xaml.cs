using TransactionMonitorMP.Context;

namespace TransactionMonitorMP;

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
}