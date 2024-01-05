using System.Reflection;
using System.Resources;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.Resources.Locale;

namespace TransactionMonitorMP.Pages;

public partial class AddTransactionPage : ContentPage
{
	private Account Account { get; set; }
    private readonly ResourceManager resourceManager = new ResourceManager("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);

    public AddTransactionPage(Account account)
	{
		Account = account;
        InitializeComponent();
        transactionTypePicker.ItemsSource = GetStringsFromResxFile(resourceManager, "txt_expense", "txt_income");
        transactionTypePicker.SelectedItem = transactionTypePicker.Items.First();
    }

    private void On_transactionTypeSelected(object sender, EventArgs e)
    {
        // TODO extend Picker class to allow string input
		//throw new NotImplementedException();
    }

    private void On_transactionNoteSelected(object sender, EventArgs e)
    {
        // TODO extend Picker class to allow string input
        throw new NotImplementedException();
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
}