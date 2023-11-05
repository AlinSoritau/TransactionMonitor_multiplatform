using TransactionMonitorMP.Context;

namespace TransactionMonitorMP;

public partial class AccountsList : ContentPage
{
	public AccountsList()
	{
		InitializeComponent();

        accounts_list.ItemsSource = AccountsContext.Accounts;
	}

    private void btn_addAccount_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new AddAccount());
    }
}