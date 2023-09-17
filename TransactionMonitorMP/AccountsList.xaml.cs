using TransactionMonitorMP.Context;

namespace TransactionMonitorMP;

public partial class AccountsList : ContentPage
{
	public AccountsList()
	{
		InitializeComponent();
	}

    private void btn_addAccount_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(PagesContext.AddAccount);
    }
}