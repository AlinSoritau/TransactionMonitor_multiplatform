using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Maui.Views;
using Serilog;
using Serilog.Core;
using TransactionMonitorMP.ExtensionClasses;
using TransactionMonitorMP.UI.ExtensionModels;

namespace TransactionMonitorMP.UI.Pages;

/// <summary>
/// FirstTimeSetupPage is the initial setup page for the application.
/// Inherited LogErrorAndShowErrorPopup does not work here, as the log file is not yet created.
/// </summary>
public partial class FirstTimeSetupPage : EnhancedContentPage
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
            var folder = await FolderPicker.PickAsync(default) ?? throw new Exception("Folder was null after using FolderPicker.");

            var rootFolder = folder.Folder.Path.ToString();
            initialLogger.Debug("Folder selected. Configuring ProgramSettings.");

            CurrentSettings = new ProgramSettings(initialLogger, rootFolder);
            SetPath(ProgramSettings.AppDataFolder);
        }
        catch (Exception ex)
        {
            initialLogger.Error($"Could not select folder: \n {ex}");
            var pop = new ErrorPopup(ex.Message, ex.StackTrace, "Could not select folder");
            this.ShowPopup(pop);
        }
    }

    private void On_btn_confirm_Clicked(object sender, EventArgs e)
    {
        initialLogger.Debug("btn_confirm Clicked");
        try
        {
            var app = (App)Application.Current;
            Directory.CreateDirectory(RootPath);

            ProgramSettings.WriteSettingsJson(app.GetSettingsPath(), CurrentSettings, app.GetInitialLogLocation());
            Directory.CreateDirectory(ProgramSettings.AccountStorageLocation);

            initialLogger.Information("Redirecting to main page. Logging will now be done in the specified folder.");
            initialLogger.Dispose();
            app.SetMainPage();
        }
        catch (Exception ex)
        {
            initialLogger.Error($"Error when writing settings: {ex.Message}\n{ex.StackTrace}");
            var pop = new ErrorPopup(ex.Message, ex.StackTrace, "Error when writing settings");
            this.ShowPopup(pop);
        }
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