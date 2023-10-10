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
		if (ValidateAccountName())
		{
			var _account = new Account
			{
				Name = accName.Text,
				Total = ValidateTotal(),
				Description = accDescription.Text,
			};

			// BUG - the context is overwritten each time an account is added
			AccountsContext.UpdateAccount(_account);
            Navigation.PushAsync(new AccountsList());
		}
    }

	private bool ValidateAccountName()
	{
		if (string.IsNullOrEmpty(accName.Text))
		{
            accName.PlaceholderColor = Colors.Red;
            accName.Placeholder = "Account name: Required*";
			return false;
		}

		return true;
	}

	private double ValidateTotal()
	{
        if (string.IsNullOrEmpty(accTotal.Text))
        {
            return 0;
        }

		try
		{
			return double.Parse(accTotal.Text);
		}
		catch
		{
			accTotal.Text = $"Could not parse the total ammount.\nSetting the account total to 0.\nThis can be changed in the account details anytime.";
			return 0;
		}
    }
}