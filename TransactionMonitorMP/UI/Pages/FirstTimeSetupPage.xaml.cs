using CommunityToolkit.Maui.Storage;
using Serilog;
using Serilog.Core;

namespace TransactionMonitorMP.UI.Pages;

public partial class FirstTimeSetupPage : ContentPage
{
    private string RootPath {  get; set; }
    readonly Logger initialLogger;
    private ProgramSettings CurrentSettings;

	public FirstTimeSetupPage(string loggerPath)
	{
		InitializeComponent();
        initialLogger = new LoggerConfiguration().WriteTo.File(loggerPath).MinimumLevel.Information().CreateLogger();
        initialLogger.Debug("Starting FirstTimeSetupPage.");

        if (string.IsNullOrEmpty(RootPath))
        {
            label_warning.IsVisible = true;
            btn_confirm.IsEnabled = false;
        }
	}

    private void On_btn_useDefaults_Clicked(object sender, EventArgs e)
    {
        initialLogger.Debug("btn_useDefaults Clicked. Using default value for root app storage folder.");
        CurrentSettings = new ProgramSettings(initialLogger, null);
        SetPath(ProgramSettings.AppDataFolder);
    }

    private async void On_btn_pickFolder_Clicked(object sender, EventArgs e)
    {
        try
        {
            initialLogger.Debug("btn_pickFolder Clicked. Opening folder browser dialog.");
            var folder = await FolderPicker.PickAsync(default);

            if (folder == null)
            {
                throw new Exception("Folder was null after using FolderPicker.");
            }

            var rootFolder = folder.Folder.Path.ToString();
            initialLogger.Debug("Folder selected. Configuring ProgramSettings.");

            CurrentSettings = new ProgramSettings(initialLogger, rootFolder);
            SetPath(ProgramSettings.AppDataFolder);
        }
        catch (Exception ex)
        {
            initialLogger.Error($"Could not select folder: \n {ex}");
        }
    }

    private void On_btn_confirm_Clicked(object sender, EventArgs e)
    {
        initialLogger.Debug("btn_confirm Clicked");
        var app = (App)Application.Current;

        ProgramSettings.WriteSettingsJson(app.GetSettingsPath(), CurrentSettings, app.GetInitialLogLocation());

        initialLogger.Information("Redirecting to main page. Logging will now be done in the specified folder.");
        initialLogger.Dispose();
        app.SetMainPage();
    }

    private void AppendLocationTo_label_currentLocation()
    {
        var rootLocation = $"{label_currentLocation.Text} {RootPath}";
        label_currentLocation.Text = rootLocation;
    }

    private void SetPath(string path)
    {
        RootPath = path;
        AppendLocationTo_label_currentLocation();
        label_warning.IsVisible = false;
        btn_confirm.IsEnabled = true;
    }
}