using System.Resources;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.Resources.Locale;

namespace TransactionMonitorMP.Pages;

public partial class AddTransactionPage : ContentPage
{
	private Account Account { get; set; }
    private readonly ResourceManager resourceManager = new ResourceManager("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);
    //TODO remove this list after implementing custom searchbar
    private readonly List<string> examples;

    public AddTransactionPage(Account account)
	{
		Account = account;
        InitializeComponent();
        transactionTypePicker.ItemsSource = GetStringsFromResxFile(resourceManager, "txt_expense", "txt_income");
        transactionTypePicker.SelectedItem = transactionTypePicker.Items.First();
        examples = new List<string>()
        {
            "Bills", "Power", "Car", "Food", "Electronics", "Water", "Drinks", "Wood"
        };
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


    // TODO add a custom class that extends searchbar. Find a way to display the listview when the item is clicked or focused
    // TODO add logic to store transaction categories and notes
    // TODO add listview popup element, complementary to the custom searchbar
    private void On_searchTextChanged(object sender, TextChangedEventArgs e)
    {
        var toSearch = categorySerachBar.Text;
        categoryListView.IsVisible= true;
        categoryListView.ItemsSource = SearchItems(toSearch);
    }

    private IEnumerable<string> SearchItems(string textPart)
    {
        return examples.Where(e => e.Contains(textPart, StringComparison.OrdinalIgnoreCase));
    }
}