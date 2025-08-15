using CommunityToolkit.Maui.Alerts;
using Serilog;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Enums;
using TransactionMonitorMP.ExtensionClasses;

namespace TransactionMonitorMP.UI.Pages;

public partial class AppSettingsPage : EnhancedContentPage
{
    private readonly int? initialIndex;
    private readonly ProgramSettings CurrentSettings;
    
	public AppSettingsPage()
	{
		InitializeComponent();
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
        var importFinishedStr = ResxLogic.GetStringFromResxFile("toast_settingsChanged");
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
            ProgramSettings.WriteSettingsJson(app.GetSettingsPath(), CurrentSettings, Path.Combine(ProgramSettings.LogsPath, "TransactionMonitor.txt"));
            Log.Logger.Information("New settings were changed successfully.");
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup("Failed to write the new settings.", ex);
        }
    }
}