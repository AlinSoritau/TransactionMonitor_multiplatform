namespace TransactionMonitorMP;

public partial class AccountsList : ContentPage
{
	public AccountsList()
	{
		InitializeComponent();
	}

    private void btn_addAccount_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new AddAccount());
    }
}