using CommunityToolkit.Maui.Views;
using System.Resources;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.Resources.Locale;
using TransactionMonitorMP.UI.ExtensionModels;

namespace TransactionMonitorMP.UI.Pages;

public partial class AddTransactionPage : ContentPage
{
	private Account Account { get; set; }
    private readonly ResourceManager resourceManager = new ResourceManager("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);
    
    public AddTransactionPage(Account account)
	{
        //popupService = Application.Current.Handler.MauiContext.Services.GetService<IPopupService>();
        Account = account;
        InitializeComponent();
        transactionTypePicker.ItemsSource = GetStringsFromResxFile(resourceManager, "txt_expense", "txt_income");
        transactionTypePicker.SelectedItem = transactionTypePicker.Items.First();
    }

    private void On_transactionTypeSelected(object sender, EventArgs e)
    {
        // TODO add custom searchbar
        //throw new NotImplementedException();
    }

    private void On_transactionNoteSelected(object sender, EventArgs e)
    {
        // TODO add custom searchbar
        //throw new NotImplementedException();
    }

    private List<string> GetStringsFromResxFile(ResourceManager resxFile, params string[] stringNames)
    {
        var valuesList = new List<string>();
        foreach (string stringName in stringNames)
        {
            valuesList.Add((string)resxFile.GetObject(stringName));
        }

        return valuesList;
    }

    private async void DisplayPopup(object sender, EventArgs e)
    {
        var pop = new ListPickComboPopup();
        this.ShowPopup(pop);
    }
}