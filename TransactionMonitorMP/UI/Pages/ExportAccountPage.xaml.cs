using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Storage;
using Serilog;
using System.Resources;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.Resources.Locale;

namespace TransactionMonitorMP.UI.Pages;

public partial class ExportAccountPage : ContentPage
{
    private readonly ResourceManager resourceManager = new ResourceManager("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);
    private Account Account { get; set; }
    private string ExportFolder = null;
	bool AppendDate = false;

	public ExportAccountPage(Account account)
	{
		Account = account;
		InitializeComponent();
	}

    private async void On_btn_pickExportFolder_Clicked(object sender, EventArgs e)
    {
        var folder = await FolderPicker.PickAsync(default);
		ExportFolder = folder.Folder.Path.ToString();
        if (!ValidateExportPath())
		{
            label_warning.IsVisible = true;
            btn_confirmExport.IsEnabled = false;
        }
		else
		{
			label_warning.IsVisible = false;
			btn_confirmExport.IsEnabled = true;
		}
    }
    
	private async void On_btn_confirmExport_Clicked(object sender, EventArgs e)
    {
		var fileName = $"{Account.Name}_export<date>.csv";
		if (AppendDate)
		{
			fileName = fileName.Replace("<date>", $"_{DateTime.Now}");
        }
		else
		{
			fileName = fileName.Replace("<date>", string.Empty);
        }

		try
		{
			var exportFilePath = Path.Combine(ExportFolder, fileName);
			Log.Logger.Information($"Staring account data export for account: {Account.Name} at target folder: {ExportFolder}");
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			var exportStartedStr = ResxLogic.GetStringFromResxFile(resourceManager, "toast_exportStarted").Replace("<Account.Name>", Account.Name);
            var toast = Toast.Make(exportStartedStr, CommunityToolkit.Maui.Core.ToastDuration.Long);
			await toast.Show(cancellationTokenSource.Token);
			var exportTask = File.WriteAllTextAsync(exportFilePath, Account.TransactionsCsvFormated).GetAwaiter();
			Navigation.PushAsync(new AccountDetailsPage(Account));

			exportTask.GetResult();
			Log.Logger.Information($"Export for account: {Account.Name} finished.");
			var exportFinishedStr = ResxLogic.GetStringFromResxFile(resourceManager, "toast_exportFinished").Replace("<Account.Name>", Account.Name);
            toast = Toast.Make(exportFinishedStr, CommunityToolkit.Maui.Core.ToastDuration.Long);
			await toast.Show(cancellationTokenSource.Token);
		}
		catch (Exception ex)
		{
            Log.Logger.Error($"Error exporting account: {Account.Name}: {ex.Message}", ex.StackTrace);
        }
    }

    private bool ValidateExportPath()
	{
		return Directory.Exists(ExportFolder);
	}

    private void On_checkbox_stateChange(object sender, CheckedChangedEventArgs e)
    {
		AppendDate = checkbox_appendDate.IsChecked;
    }
}