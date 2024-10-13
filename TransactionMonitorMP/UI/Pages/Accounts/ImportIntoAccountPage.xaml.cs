using CommunityToolkit.Maui.Alerts;
using Serilog;
using System.Resources;
using System.Text.RegularExpressions;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Mappers;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.Resources.Locale;

namespace TransactionMonitorMP.UI.Pages.Accounts;

public partial class ImportIntoAccountPage : ContentPage
{
    private readonly ResourceManager resourceManager = new ResourceManager("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);
    private Account Account { get; set; }
	private string FilePath {  get; set; }
	private string FileText { get; set; }
    private string LineSeparator { get; set; }

	public ImportIntoAccountPage(Account account)
	{
		Account = account;
		InitializeComponent();
	}

    private async void On_btn_selectFile_Clicked(object sender, EventArgs e)
    {
		var file = await FilePicker.PickAsync();
        try
        {
            FilePath = file.FullPath;

            label_selectedFilePath.Text = file.FileName;

            if (ValidateFile())
            {
                btn_confirmImport.IsEnabled = true;
                label_wrnInvalidFile.IsVisible = false;
                label_selectedFileRowCount.IsVisible = true;
            }
            else
            {
                label_wrnInvalidFile.IsVisible = true;
                label_selectedFileRowCount.IsVisible = false;
                btn_confirmImport.IsEnabled = false;
            }
        }
        catch (Exception ex)
        {
            Log.Logger.Error($"Could not validate selected file: {ex.Message}", ex.StackTrace);
        }
    }

    private async void On_btn_confirmImport_Clicked(object sender, EventArgs e)
    {
        section_progress.IsVisible = true;
        var transactionsToImport = CsvMapper.ReadValuesFromCsvString(FileText, LineSeparator);
        
        await ImportTransactions(Account, transactionsToImport);
        await ShowFinishToast();
        Thread.Sleep(1000);

        AccountsContext.UpdateAccount(Account, true);
        Navigation.PushAsync(new AccountDetailsPage(Account));
    }

    private bool ValidateFile()
	{
		if (!File.Exists(FilePath))
		{
			return false;
		}
		if (!FilePath.EndsWith(".csv", StringComparison.InvariantCultureIgnoreCase))
		{
			return false;
		}

		FileText = File.ReadAllText(FilePath);

        // Count without headers
        LineSeparator = "\r\n";
        var rows = new Regex(Regex.Escape("\r\n")).Matches(FileText).Count - 1;

        if (rows <= 0)
        {
            rows = new Regex(Regex.Escape("\n")).Matches(FileText).Count - 1;
            if (rows < 0)
            {
                return false;
            }
            LineSeparator = "\n";
        }

        label_selectedFileRowCount.Text = label_selectedFileRowCount.Text.Replace("<rows>", rows.ToString());

        return true;
	}

    private async Task ImportTransactions(Account account, List<Dictionary<string, string>> transactionsToImport)
    {
        for (int i = 0; i < transactionsToImport.Count; i++)
        {
            var _transaction = new Transaction(transactionsToImport[i]);
            account.AddTransaction(_transaction);
            double currentProgress = (double)(i + 1) / (double)transactionsToImport.Count;
            await progressBar_import.ProgressTo(currentProgress, 1, Easing.Linear);
        }
    }

    private async Task ShowFinishToast()
    {
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        var importFinishedStr = ResxLogic.GetStringFromResxFile(resourceManager, "toast_importFinished");
        var toast = Toast.Make(importFinishedStr, CommunityToolkit.Maui.Core.ToastDuration.Long);
        await toast.Show(cancellationTokenSource.Token);
    }
}