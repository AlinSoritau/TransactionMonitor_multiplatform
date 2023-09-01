namespace TransactionMonitorMP;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
	}

    private void OnDeleteDisClick(object sender, EventArgs e)
    {
        Navigation.PushAsync(new SecondAcitvity());
    }
}