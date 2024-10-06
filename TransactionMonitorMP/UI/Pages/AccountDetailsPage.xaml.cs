using CommunityToolkit.Maui.Views;
using Serilog;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.UI.ExtensionModels;

namespace TransactionMonitorMP.UI.Pages;

//TODO IMPORTANT extend ContentPage to add logic to remove current page from the navigation stack
//TODO implement box view, for swiping left and right to change the transactions viewing date
//TODO remove this label when implementing transaction view
//TODO implement transaction tapped event
//TODO refactor: move import and export buttons under an account management view
//TODO add possibility to adjust account sum
//TODO add possibility to edit existing transactions
//TODO add possibility to delete transactions

public partial class AccountDetailsPage : ContentPage
{
    private const string btn_editAccount = "btn_editAccount";
    private const string btn_importIntoAccount = "btn_importIntoAccount";
    private const string btn_exportAccount = "btn_exportAccount";
    private const string btn_cancel = "btn_cancel";

    public Account Account { get; set; }

	public AccountDetailsPage(Account account)
	{
        try
        {
            Log.Logger.Debug($"Creating AccountDetailsPage for account named: {account.Name}");
            Account = account;
        }
        catch (Exception ex)
        {
            Log.Logger.Error($"Error when trying to create AccountDetailsPage for: {account.Name}, {ex}", ex.StackTrace);
        }
	}

    protected override void OnAppearing()
    {
        try
        {
            Log.Logger.Debug($"Initializing AccountDetailsPage for account named: {Account.Name}");
            BindingContext = this;
            InitializeComponent();
            listView_transactions.IsVisible = true;
            var source = SelectLatestTransactions();
            listView_transactions.ItemsSource = source;
            label_transactionCount.Text = $"Number of transactions: {Account.Transactions.Count}";
        }
        catch (Exception ex)
        {
            Log.Logger.Error($"Error when trying to display account details for: {Account.Name}, {ex.Message}", ex.StackTrace);
        }
    }

    private void On_btn_add_transaction_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new AddTransactionPage(Account));
    }

    private async void On_btn_manage_account_clicked(object sender, EventArgs e)
    {
        try
        {
            // Display the buttons popup
            var pop = new ButtonsPopup([btn_editAccount, btn_exportAccount, btn_importIntoAccount, btn_cancel]);
            this.ShowPopup(pop);

            // Get result for clicked button
            var action = await pop.ResultTask;

            // Handle the action for the clicked button
            switch (action)
            {
                case btn_editAccount:
                    On_btn_editAccount_Clicked(sender, e);
                    break;
                case btn_exportAccount:
                    On_btn_export_Clicked(sender, e);
                    break;
                case btn_importIntoAccount:
                    On_btn_export_Clicked(sender, e);
                    break;
            }
        }
        catch (Exception ex)
        {
            Log.Logger.Error($"Error when trying to display account details for: {Account.Name}, {ex.Message}", ex.StackTrace);
        }
    }

    private void On_btn_export_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ExportAccountPage(Account));
    }

    private void On_btn_import_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ImportIntoAccountPage(Account));
    }

    private void On_btn_editAccount_Clicked(object sender, EventArgs e)
    {
        throw new NotImplementedException("Edit account action is not supported yet.");
    }

    private List<Transaction> SelectLatestTransactions()
    {
        if (Account.Transactions.Count < 1)
        {
            return [];
        }

        var lastTransaction = Account.Transactions.OrderByDescending(t => t.Date).FirstOrDefault();
        var transactionsForLatestDate = Account.Transactions.Where(t => t.Date.Equals(lastTransaction.Date)).OrderByDescending(t => t.Id).ToList();
        return transactionsForLatestDate;
    }
}