using CommunityToolkit.Maui.Views;

namespace TransactionMonitorMP.UI.ExtensionModels;

public partial class ListPickComboPopup : Popup
{
    private List<string> examples;

    // TODO add a custom class that extends searchbar. Find a way to display the listview when the item is clicked or focused
    // TODO add logic to store transaction categories and notes
    // TODO add listview popup element, complementary to the custom searchbar
    public ListPickComboPopup()
	{
        examples = new List<string>()
        {
            "Bills", "Power", "Car", "Food", "Electronics", "Water", "Drinks", "Wood"
        };
        InitializeComponent();
	}

    private void On_ConfirmClicked(object sender, EventArgs e)
    {
        Close();
    }

    private IEnumerable<string> SearchItems(string textPart)
    {
        return examples.Where(e => e.Contains(textPart, StringComparison.OrdinalIgnoreCase));
    }

    private void On_TextChanged(object sender, TextChangedEventArgs e)
    {
        var toSearch = categorySearchBar.Text;

        if (toSearch != string.Empty)
        {
            categoryListView.IsVisible = true;
            categoryListView.ItemsSource = SearchItems(toSearch);
        }
    }

    // TODO return selected item as string, to list in the combo that triggers the popup
    private void On_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        categorySearchBar.Text = string.Empty;
        categorySearchBar.Placeholder = e.SelectedItem as string; 
        categoryListView.IsVisible = false;
    }
}