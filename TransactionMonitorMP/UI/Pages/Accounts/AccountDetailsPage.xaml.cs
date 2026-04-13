using CommunityToolkit.Maui.Views;
using Serilog;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.ExtensionClasses;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.UI.ExtensionModels;
using TransactionMonitorMP.UI.Pages.Transactions;

namespace TransactionMonitorMP.UI.Pages.Accounts;

public partial class AccountDetailsPage : EnhancedContentPage
{
    // Account buttons
    private const string btn_editAccount = "btn_editAccount";
    private const string btn_importIntoAccount = "btn_importIntoAccount";
    private const string btn_exportAccount = "btn_exportAccount";
    private const string btn_cancel = "btn_cancel";
    private const string btn_deleteAccount = "btn_deleteAccount";

    // Transaction buttons
    private const string btn_deleteTransaction = "btn_deleteTransaction";
    private const string btn_editTransaction = "btn_editTransaction";
    private const string btn_duplicate = "btn_duplicate";

    private List<DateTime> transactionDates;

    public Account Account { get; set; }

	public AccountDetailsPage(Account account)
	{
        try
        {
            Log.Logger.Debug($"Creating AccountDetailsPage for account named: {account.Name}");
            Account = account;
            InitializeComponent();
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup($"Error when trying to create AccountDetailsPage for: {account.Name}", ex);
        }
	}

    protected override void OnAppearing()
    {
        try
        {
            Log.Logger.Debug($"Initializing AccountDetailsPage for account named: {Account.Name}");
            BindingContext = this;
            label_accountTotal.Text = Account.Total.ToString("F2");
            listView_transactions.IsVisible = true;
            transactionDates = GetDaysWithTransactions();
            picker_selectedDate.Date = transactionDates.Count == 0 ? DateTime.Today : transactionDates.Last();
            UpdateListViewItemSource();
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup($"Error when trying to display account details for: {Account.Name}", ex);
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
            // Display the manage account buttons popup
            var pop = new ButtonsPopup(CreateManageAccountPopupButtonsList(), alignToBottom: true);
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
                    On_btn_import_Clicked(sender, e);
                    break;
                case btn_deleteAccount:
                    throw new NotImplementedException();
            }
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup("Error when trying to display manage account popup", ex);
        }
    }

    private static List<ButtonDetails> CreateManageAccountPopupButtonsList()
    {
        var buttonsList = new List<ButtonDetails>();
        {
            buttonsList.Add(new(btn_editAccount));
            buttonsList.Add(new(btn_exportAccount));
            buttonsList.Add(new(btn_importIntoAccount));
            buttonsList.Add(new(btn_deleteAccount, Application.Current?.Resources["DeleteButtonStyle"] as Style));
            buttonsList.Add(new(btn_cancel, Application.Current?.Resources["CancelButtonStyle"] as Style));
        }

        return buttonsList; 
    }

    private static List<ButtonDetails> CreateEditTransactionButtonsPopupList()
    {
        var buttonsList = new List<ButtonDetails>();
        {
            buttonsList.Add(new(btn_editTransaction));
            buttonsList.Add(new(btn_duplicate));
            buttonsList.Add(new(btn_deleteTransaction, Application.Current?.Resources["DeleteButtonStyle"] as Style));
            buttonsList.Add(new(btn_cancel, Application.Current?.Resources["CancelButtonStyle"] as Style));
        }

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

    private void On_btn_editTransaction_Clicked(object sender, EventArgs e, int transactionId)
    {
        var transaction = Account.Transactions.Single(t => t.Id == transactionId);
        Navigation.PushAsync(new EditTransactionPage(Account, transaction));
    }

    private void On_btn_duplicateTransaction_Clicked(object sender, EventArgs e, int transactionId)
    {
        var transaction = Account.Transactions.Single(t => t.Id == transactionId);
        var newTransaction = new Transaction(transaction);

        try
        {
            Account.AddTransaction(newTransaction);
            AccountsContext.UpdateAccount(Account);
            Navigation.PushAsync(new AccountDetailsPage(Account));
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup($"Error when trying to duplicate transaction: {transactionId} for account: {Account.Name}", ex);
        }
    }

    private async void On_btn_deleteTransaction_Clicked(object sender, EventArgs e, int transactionId)
    {
        try
        {
            var transaction = Account.Transactions.Single(t => t.Id == transactionId);

            // Display the delete transaction warning popup
            var pop = new WarningPopup(
                title: ResxLogic.GetStringFromResxFile("ttl_deleteTransaction"),
                warningText: ResxLogic.GetStringFromResxFile("wrn_delete"));
            this.ShowPopup(pop);

            // Get result for clicked button
            var deletionConfirmed = await pop.ResultTask;

            if (deletionConfirmed)
            {
                Account.DeleteTransaction(transaction);
                AccountsContext.UpdateAccount(Account);
                DiscardPreviousPage();
                Navigation.PushAsync(new AccountDetailsPage(Account));
            }
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup($"Error when trying to delete transaction: {transactionId} for account: {Account.Name}", ex);
        }
    }

    private async void On_TransactionOptions_Clicked(object sender, EventArgs e)
    {
        try
        {
            var automationId = sender.GetType().GetProperty("AutomationId");
            var transactionId = int.Parse(automationId.GetValue(sender).ToString());

            // Display the manage account buttons popup
            var pop = new ButtonsPopup(CreateEditTransactionButtonsPopupList());
            this.ShowPopup(pop);

            // Get result for clicked button
            var action = await pop.ResultTask;

            // Handle the action for the clicked button
            switch (action)
            {
                case btn_editTransaction:
                    On_btn_editTransaction_Clicked(sender, e, transactionId);
                    break;
                case btn_duplicate:
                    On_btn_duplicateTransaction_Clicked(sender, e, transactionId);
                    break;
                case btn_deleteTransaction:
                    On_btn_deleteTransaction_Clicked(sender, e, transactionId);
                    break;
            }
        }
        catch (Exception ex)
        {
            LogErrorAndShowErrorPopup($"Error when trying to display transaction opetions", ex);
        }
    }

    /// <summary>
    /// Handles listView_transactions.ItemsSource when a different date is selected
    /// </summary>
    private void On_dateChanged(object sender, DateChangedEventArgs e)
    {
        UpdateListViewItemSource();
    }

    private void On_btn_previous_Clicked(object sender, EventArgs e)
    {
        UpdateDateFromIndex(-1);
    }

    private void On_btn_next_Clicked(object sender, EventArgs e)
    {
        UpdateDateFromIndex(1);
    }

    private void UpdateListViewItemSource()
    {
        var transactionsToDisplay = Account.Transactions.Where(t => t.Date.Equals(picker_selectedDate.Date)).OrderByDescending(t => t.Id).ToList();

        double sum = 0;

        foreach (var transaction in transactionsToDisplay)
        {
            sum += transaction.Amount;
        }

        listView_transactions.ItemsSource = transactionsToDisplay;
        label_spentDay.Text = sum.ToString("F2");
    }

    private void UpdateDateFromIndex(int indexModifier)
    {
        var selectedDate = picker_selectedDate.Date;
        var currentIndex = transactionDates.FindIndex(d => d.Equals(selectedDate));

        if (currentIndex < 0)
        {
            picker_selectedDate.Date = FindNeareastDate(selectedDate, indexModifier > 0);
        }
        else
        {
            var updatedIndex = currentIndex + indexModifier;
            if (updatedIndex < 0 || updatedIndex >= transactionDates.Count)
            {
                picker_selectedDate.Date = FindNeareastDate(selectedDate, indexModifier > 0);
            }
            else
            {
                picker_selectedDate.Date = transactionDates[updatedIndex];
            }
        }
    }

    /// <summary>
    /// Finds the nearest date with transactions, based on the selected date. If future is true, it finds the nearest future date, otherwise it finds the nearest past date. If no such date is found, it returns the first or last date in the list.
    /// </summary>
    /// <param name="selectedDate"></param>
    /// <param name="future"></param>
    /// <returns></returns>
    private DateTime FindNeareastDate(DateTime selectedDate, bool future)
    {
        if (future)
        {
            foreach (var date in transactionDates)
            {
                if (date > selectedDate)
                {
                    return date;
                }
            }

            return transactionDates.First();
        }
        else
        {
            var reversedDates = transactionDates.AsEnumerable().Reverse();
            foreach (var date in reversedDates)
            {
                if (date < selectedDate)
                {
                    return date;
                }
            }

            return transactionDates.Last();
        }
    }

    /// <summary>
    /// Reads all dates for the transactions and sotrts the list from first to latest.
    /// </summary>
    /// <returns>A DateTime list with the days where transactions were logged or an empty list if no transactions are found.</returns>
    private List<DateTime> GetDaysWithTransactions()
    {
        if (Account.Transactions.Count < 1)
        {
            return [];
        }

        var transactionDates = new List<DateTime>();

        foreach (var transaction in Account.Transactions)
        {
            if (!transactionDates.Contains(transaction.Date))
            {
                transactionDates.Add(transaction.Date);
            }
        }

        return transactionDates.OrderBy(t => t.Date).ToList();
    }
}