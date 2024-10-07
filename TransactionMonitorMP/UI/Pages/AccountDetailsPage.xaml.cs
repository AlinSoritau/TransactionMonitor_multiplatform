using CommunityToolkit.Maui.Views;
using Serilog;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.UI.ExtensionModels;

namespace TransactionMonitorMP.UI.Pages;

//TODO IMPORTANT extend ContentPage to add logic to remove current page from the navigation stack
//TODO implement box view, for swiping left and right to change the transactions viewing date
//TODO remove this label when implementing transaction view
//TODO implement transaction tapped event
//TODO add possibility to edit existing transactions
//TODO add possibility to delete transactions
//TODO add possibility to delete accounts

public partial class AccountDetailsPage : ContentPage
{
    private const string btn_editAccount = "btn_editAccount";
    private const string btn_importIntoAccount = "btn_importIntoAccount";
    private const string btn_exportAccount = "btn_exportAccount";
    private const string btn_cancel = "btn_cancel";
    private const string btn_deleteAccount = "btn_deleteAccount";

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
            var pop = new ButtonsPopup(CreateManageAccountPopupButtonsDictionary());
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
                case btn_deleteAccount:
                    throw new NotImplementedException();
            }
        }
        catch (Exception ex)
        {
            Log.Logger.Error($"Error when trying to display account details for: {Account.Name}, {ex.Message}", ex.StackTrace);
        }
    }

    private static List<ButtonDetails> CreateManageAccountPopupButtonsDictionary()
    {
        var buttonsList = new List<ButtonDetails>();
        {
            buttonsList.Add(new(btn_editAccount, Colors.Aquamarine, Colors.DarkBlue));
            buttonsList.Add(new(btn_exportAccount, Colors.Aquamarine, Colors.DarkBlue));
            buttonsList.Add(new(btn_importIntoAccount, Colors.Aquamarine, Colors.DarkBlue));
            buttonsList.Add(new(btn_deleteAccount, Colors.PaleVioletRed, Colors.DarkBlue));
            buttonsList.Add(new(btn_cancel, Colors.Gray, Colors.DarkBlue));
        };

        return buttonsList;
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
        Navigation.PushAsync(new EditAccountPage(Account));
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