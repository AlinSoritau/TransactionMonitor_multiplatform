namespace TransactionMonitorMP;

public partial class SecondAcitvity : ContentPage
{
	public SecondAcitvity()
	{
		InitializeComponent();
	}

    private void BackMain_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new MainPage());
    }
}