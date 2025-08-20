using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Storage;
using Serilog;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Enums;
using TransactionMonitorMP.ExtensionClasses;

namespace TransactionMonitorMP.UI.Pages;

public partial class AppSettingsPage : EnhancedContentPage
{
    private readonly int? initialIndex;
    private readonly ProgramSettings CurrentSettings;
    string newAppFolder;
    string oldAppFolder;
    
	public AppSettingsPage()
	{
		InitializeComponent();
        picker_logLevel.ItemsSource = Enum.GetValues(typeof (LoggingLevel)).Cast<LoggingLevel>().ToList();
        CurrentSettings = ProgramSettings.GetCurrentSettings();
        initialIndex = (int)ProgramSettings.LoggingLevel;
        picker_logLevel.SelectedIndex = (int)initialIndex;
        lbl_locationPath.Text = ProgramSettings.AppDataFolder;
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
        try
        {
            if (newAppFolder != null && !string.Equals(newAppFolder, ProgramSettings.AccountStorageLocation, StringComparison.OrdinalIgnoreCase))
            {
                Log.Logger.Information($"Changing account storage location from {ProgramSettings.AccountStorageLocation} to {newAppFolder}");
                MoveFilesToNewLocation(ProgramSettings.AppDataFolder, newAppFolder);
                CleanOldFolder();
                ProgramSettings.ChangeSettings(appDataFolder: newAppFolder);
            }

            await WriteNewSettingsAsync();

            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

            // Redirect to main page
            var importFinishedStr = ResxLogic.GetStringFromResxFile("toast_settingsChanged");
            var toast = Toast.Make(importFinishedStr, CommunityToolkit.Maui.Core.ToastDuration.Long);
            await toast.Show(cancellationTokenSource.Token);

            await Shell.Current.GoToAsync("//AccountsListPage");
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup("Failed to write the new settings.", ex);
        }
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

    /// <summary>
    /// Moves files from the old folder to the new folder.
    /// </summary>
    /// <param name="oldFolder"></param>
    /// <param name="newFolder"></param>
    private void MoveFilesToNewLocation(string oldFolder, string newFolder)
    {
        //TODO test this
        try
        {
            // Ensure destination exists
            Log.Logger.Information($"Moving files from {oldFolder} to {newFolder}");
            Directory.CreateDirectory(newFolder);
            oldAppFolder = oldFolder;

            // Copy all files
            foreach (var filePath in Directory.GetFiles(oldFolder, "*", SearchOption.AllDirectories))
            {
                var relativePath = Path.GetRelativePath(oldFolder, filePath);
                var destFilePath = Path.Combine(newFolder, relativePath);

                Directory.CreateDirectory(Path.GetDirectoryName(destFilePath)!);
                File.Copy(filePath, destFilePath, overwrite: true);
            }

            // Copy all subdirectories (structure only, files already copied)
            foreach (var dirPath in Directory.GetDirectories(oldFolder, "*", SearchOption.AllDirectories))
            {
                var relativeDir = Path.GetRelativePath(oldFolder, dirPath);
                var destDir = Path.Combine(newFolder, relativeDir);
                Directory.CreateDirectory(destDir);
            }
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup("Failed to move files to the new location.", ex);
        }
    }

    private void CleanOldFolder()
    {
        Log.Logger.Information($"Cleaning old folder: {oldAppFolder}");
        Directory.Delete(oldAppFolder, true);
    }

    private async void On_btn_pickFolder_Clicked(object sender, EventArgs e)
    {
        try
        {
            var folder = await FolderPicker.PickAsync(default) ?? throw new Exception("Folder was null after using FolderPicker.");
            var folderName = $"Test_{Guid.NewGuid()}";
            var folderPath = Path.Combine(folder.Folder.Path, folderName);
            Directory.CreateDirectory(folderPath);
            Directory.Delete(folderPath, true);
            newAppFolder = folder.Folder.Path;
            lbl_locationPath.Text = newAppFolder;
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup("Failed to pick a folder for account storage.", ex);
        }
    }
}