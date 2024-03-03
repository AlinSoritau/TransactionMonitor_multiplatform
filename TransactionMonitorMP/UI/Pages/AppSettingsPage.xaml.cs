namespace TransactionMonitorMP.UI.Pages;

public partial class AppSettingsPage : ContentPage
{
	public AppSettingsPage()
	{
		InitializeComponent();
        btn_loggingLevel.Text = ProgramSettings.LoggingLevel.ToString();
    }

    private void btn_loggingLevel_Clicked(object sender, EventArgs e)
    {
        
    }

    private void on_logLevelChanged(object sender, EventArgs e)
    {
        var selectedItem = sender as MenuFlyoutItem;
        var logLevel = selectedItem.Text;
    }
}