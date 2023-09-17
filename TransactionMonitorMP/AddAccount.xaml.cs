using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP;

public partial class AddAccount : ContentPage
{
	public AddAccount()
	{
		InitializeComponent();
	}

    private void btn_add_Clicked(object sender, EventArgs e)
    {
		var _account = new Account
		{
			Name = accName.Text
		};

		Navigation.PushAsync(PagesContext.AccountsList);
    }
}