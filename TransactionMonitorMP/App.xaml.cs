namespace TransactionMonitorMP;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();

        var settingsExist = File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json"));

        // TODO find a way to configure settings.json before initializing the AppShell
        // First time setup if settings.json does not exist
        if (settingsExist)
        {
            MainPage = new FirstTimeSetup();
        }
        MainPage = new AppShell();
    }
}
