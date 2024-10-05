using CommunityToolkit.Maui.Alerts;
using Serilog;
using System.Resources;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Enums;
using TransactionMonitorMP.Resources.Locale;

namespace TransactionMonitorMP.UI.Pages;

//TODO add option to change account storage folder
public partial class AppSettingsPage : ContentPage
{
    private readonly int? initialIndex;
    private readonly ResourceManager resourceManager;
    private readonly ProgramSettings CurrentSettings;
    
	public AppSettingsPage()
	{
		InitializeComponent();
        resourceManager = new ResourceManager("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);
        picker_logLevel.ItemsSource = Enum.GetValues(typeof (LoggingLevel)).Cast<LoggingLevel>().ToList();
        CurrentSettings = ProgramSettings.GetCurrentSettings();
        initialIndex = (int)ProgramSettings.LoggingLevel;
        picker_logLevel.SelectedIndex = (int)initialIndex;
    }

    private void on_logLevelChanged(object sender, EventArgs e)
    {
        int currentIndex = picker_logLevel.SelectedIndex;

        if (currentIndex != initialIndex)
        {
            label_logLevelChangedWarn.IsVisible = true;
            ProgramSettings.LoggingLevel = (LoggingLevel)currentIndex;
        }
    }

    private async void on_btn_Cancel_clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AccountsListPage");
    }

    private async void on_btn_Confirm_clicked(object sender, EventArgs e)
    {
        await WriteNewSettingsAsync();

        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        var importFinishedStr = ResxLogic.GetStringFromResxFile(resourceManager, "toast_settingsChanged");
        var toast = Toast.Make(importFinishedStr, CommunityToolkit.Maui.Core.ToastDuration.Long);
        await toast.Show(cancellationTokenSource.Token);

        await Shell.Current.GoToAsync("//AccountsListPage");
    }

    private async Task WriteNewSettingsAsync()
    {
        try
        {
            Log.Logger.Information("Writing the new settings.");
            var app = (App)Application.Current;
            ProgramSettings.WriteSettingsJson(app.GetSettingsPath(), CurrentSettings, Path.Combine(ProgramSettings.LogsPath, "TransactionMonitor.log"));
            Log.Logger.Information("New settings were changed successfully.");
        }
        catch (Exception ex)
        {
            Log.Logger.Error("Failed to write the new settings.", ex.Message, ex.StackTrace);
        }
    }
}