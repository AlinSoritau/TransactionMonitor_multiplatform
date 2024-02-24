using CommunityToolkit.Maui.Views;
using Serilog;
using System.Resources;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.Resources.Locale;
using TransactionMonitorMP.UI.ExtensionModels;

namespace TransactionMonitorMP.UI.Pages;

public partial class AddTransactionPage : ContentPage
{
	private Account Account { get; set; }
    private Transaction TransactionToAdd { get; set; }
    private bool positiveTransaction = false;
    private readonly ResourceManager resourceManager = new ResourceManager("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);

    // TODO persist lists with categories and notes
    // Delete this after
    List<string> examples = new()
        {
            "Bills", "Power", "Car", "Food", "Electronics", "Water", "Drinks", "Wood"
        };

    public AddTransactionPage(Account account)
	{
        Log.Logger.Debug($"Initializing AddTransactionPage for account named: {account.Name}");
        Account = account;
        InitializeComponent();
        transactionTypePicker.ItemsSource = ResxLogic.GetStringsFromResxFile(resourceManager, "txt_expense", "txt_income");
        transactionTypePicker.SelectedItem = transactionTypePicker.Items.First();
        TransactionToAdd = new Transaction { Amount = 0 };
    }

    // Date changed
    private void On_dateChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        TransactionToAdd.Date = datePicker.Date;
    }

    // Transaction type changed
    private void On_transactionTypeSelected(object sender, EventArgs e)
    {
        positiveTransaction = transactionTypePicker.SelectedItem.Equals(ResxLogic.GetStringFromResxFile(resourceManager, "txt_income"));
    }

    // Amount entered
    private void On_amountChanged(object sender, TextChangedEventArgs e)
    {
        var successfulParse = double.TryParse(transactionAmount.Text, out var amount);
        if (!successfulParse)
        {
            return;
        }
        TransactionToAdd.Amount = amount;
        transactionAmount.BackgroundColor = Colors.Transparent;
    }

    // Category selected
    private async void On_changeCategoryClicked(object sender, EventArgs e)
    {
        var pop = new ListPickComboPopup(ResxLogic.GetStringFromResxFile(resourceManager, "txt_category"), examples);
        this.ShowPopup(pop);
        categoryEntry.Text = await pop._resultTask;
        categoryEntry.BackgroundColor = Colors.Aquamarine;
        TransactionToAdd.Category = categoryEntry.Text;
    }

    // Note selected
    private async void On_changeDetalisClicked(object sender, EventArgs e)
    {
        var pop = new ListPickComboPopup(ResxLogic.GetStringFromResxFile(resourceManager, "txt_transactionDetails"), examples);
        this.ShowPopup(pop);
        detailsEntry.Text = await pop._resultTask;
        TransactionToAdd.Note = detailsEntry.Text;
    }

    // Confirmation button - validate and add transaction
    private void On_btn_addClicked(object sender, EventArgs e)
    {
        if (!ValidateEnteredData())
        {
            label_infoRequired.IsVisible = true;
        }
        else
        {
            if (!positiveTransaction)
            {
                TransactionToAdd.Amount = TransactionToAdd.Amount * -1;
            }
            else
            {
                TransactionToAdd.Amount = Math.Abs(TransactionToAdd.Amount);
            }

            try
            {
                TransactionToAdd.Note = detailsEntry.Text;
                Account.AddTransaction(TransactionToAdd);
                AccountsContext.UpdateAccount(Account);
                Navigation.PushAsync(new AccountDetailsPage(Account));
                Log.Logger.Debug("Successfully added transaction.");
            }
            catch (Exception ex)
            {
                Log.Logger.Error($"Error while adding transaction: {ex.Message}", ex.StackTrace);
            }
        }
    }

    private bool ValidateEnteredData()
    {
        var validationResult = true;

        // Category validation
        if (string.IsNullOrEmpty(categoryEntry.Text))
        {
            categoryEntry.BackgroundColor = Colors.Red;
            validationResult = false;
        }

        // Amount validation
        if (!double.TryParse(transactionAmount.Text, out _))
        {
            transactionAmount.BackgroundColor = Colors.Red;
            validationResult = false;
        }

        return validationResult;
    }
}