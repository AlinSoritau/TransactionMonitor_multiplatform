using Serilog;

namespace TransactionMonitorMP;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
        Log.Logger.Debug("Initializing main page.");
		InitializeComponent();
	}

    private void OnDeleteDisClick(object sender, EventArgs e)
    {
        Navigation.PushAsync(new AccountsListPage());
    }
}