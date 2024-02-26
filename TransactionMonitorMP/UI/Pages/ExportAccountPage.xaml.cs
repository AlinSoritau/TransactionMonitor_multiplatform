using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Storage;
using Serilog;
using System.Resources;
using System.Text;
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
            label_folderPath.Text = ExportFolder;
        }
	}

	private async void On_btn_confirmExport_Clicked(object sender, EventArgs e)
	{
		var fileName = $"{Account.Name}_export<date>.csv";
		if (AppendDate)
		{
			var date = DateTime.Now;
			var dateString = $"{date.Day}-{date.Month}-{date.Year}_{date.Hour}{date.Minute}{date.Second}";
            fileName = fileName.Replace("<date>", $"_{dateString}");
		}
		else
		{
			fileName = fileName.Replace("<date>", string.Empty);
		}

		try
		{
			// Create file
			var exportFilePath = Path.Combine(ExportFolder, fileName);
			Log.Logger.Information($"Staring account data export for account: {Account.Name} at target folder: {ExportFolder}");
			var exportStartedStr = ResxLogic.GetStringFromResxFile(resourceManager, "toast_exportStarted").Replace("<Account.Name>", Account.Name);
			await MakeToast(exportStartedStr);

			// Start export
			var exportTaskAwaiter = WriteTransactionsToFile(exportFilePath).GetAwaiter();
			Navigation.PushAsync(new AccountDetailsPage(Account));

			// Notifiy export finished
			exportTaskAwaiter.GetResult();
			Log.Logger.Information($"Export for account: {Account.Name} finished.");
			var exportFinishedStr = ResxLogic.GetStringFromResxFile(resourceManager, "toast_exportFinished").Replace("<Account.Name>", Account.Name);
			MakeToast(exportFinishedStr);

		}
		catch (Exception ex)
		{
			Log.Logger.Error($"Error exporting account: {Account.Name}: {ex.Message}", ex.StackTrace);
			var exportErrorToast = ResxLogic.GetStringFromResxFile(resourceManager, "err_exportError");
			MakeToast(exportErrorToast);
		}
	}

	/// <summary>
	/// Converts and writes all transactions to the export CSV file
	/// </summary>
	/// <param name="exportFilePath"></param>
	/// <returns></returns>
	private async Task WriteTransactionsToFile(string exportFilePath)
	{
        var csvBuilder = new StringBuilder();

        // Headers
        var headers = typeof(Transaction).GetProperties().Select(p => p.Name);
        foreach (var header in headers)
        {
            csvBuilder.Append(header).Append(",");
        }
        csvBuilder.Remove(csvBuilder.Length - 1, 1);
        csvBuilder.Append("\r\n");

		File.WriteAllText(exportFilePath, csvBuilder.ToString());

		// Actual transactions
		var transactionsCsvFormated = new List<string>();
        foreach (var transaction in Account.Transactions)
        {
			transactionsCsvFormated.Add($"{transaction.ToCsvFormat()}");
        }

		// TODO fix issue on Android where new lines are only \n nor \r\n
		File.AppendAllLinesAsync(exportFilePath, transactionsCsvFormated);
    }

	private async Task MakeToast(string toastMessage)
	{
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        var toast = Toast.Make(toastMessage, CommunityToolkit.Maui.Core.ToastDuration.Long);
        await toast.Show(cancellationTokenSource.Token);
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