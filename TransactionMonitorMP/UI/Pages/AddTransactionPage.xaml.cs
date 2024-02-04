using CommunityToolkit.Maui.Views;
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
    private readonly ResourceManager resourceManager = new ResourceManager("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);
    List<string> examples = new List<string>()
        {
            "Bills", "Power", "Car", "Food", "Electronics", "Water", "Drinks", "Wood"
        };

    public AddTransactionPage(Account account)
	{
        //popupService = Application.Current.Handler.MauiContext.Services.GetService<IPopupService>();
        Account = account;
        InitializeComponent();
        transactionTypePicker.ItemsSource = ResxLogic.GetStringsFromResxFile(resourceManager, "txt_expense", "txt_income");
        transactionTypePicker.SelectedItem = transactionTypePicker.Items.First();
    }

    private void On_transactionTypeSelected(object sender, EventArgs e)
    {
        //throw new NotImplementedException();
    }

    private void On_transactionNoteSelected(object sender, EventArgs e)
    {
        //throw new NotImplementedException();
    }

    private async void On_changeCategoryClicked(object sender, EventArgs e)
    {
        var pop = new ListPickComboPopup(ResxLogic.GetStringFromResxFile(resourceManager, "txt_category"), examples);
        this.ShowPopup(pop);
        categoryEntry.Text = await pop._resultTask;
    }
}