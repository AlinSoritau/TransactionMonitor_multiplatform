using CommunityToolkit.Maui.Views;

namespace TransactionMonitorMP.UI.ExtensionModels;

public partial class ListPickComboPopup : Popup
{
    private TaskCompletionSource<string> _taskCompletionSource;
    internal Task<string> _resultTask => _taskCompletionSource.Task;
    
    private List<string> SearchList;

    // TODO add logic to store transaction categories and notes
    public ListPickComboPopup(string searchPlaceholder, List<string> searchList)
	{
        SearchList = searchList;
        InitializeComponent();
        filter_searchbar.Placeholder = searchPlaceholder;
        _taskCompletionSource = new TaskCompletionSource<string>();
	}

    private void On_ConfirmClicked(object sender, EventArgs e)
    {
        if (btn_Confirm.IsEnabled)
        {
            _taskCompletionSource.SetResult(filter_searchbar.Text);
            Close();
        }

    }

    private void On_TextChanged(object sender, TextChangedEventArgs e)
    {
        var toSearch = filter_searchbar.Text;

        if (toSearch != string.Empty)
        {
            searchResultsListView.IsVisible = true;
            searchResultsListView.ItemsSource = SearchItems(toSearch);
        }

        btn_Confirm.IsEnabled = ValidateReturnDataAndSetTaskResult();
    }

    private void On_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        filter_searchbar.Text = e.SelectedItem as string; 
        searchResultsListView.IsVisible = false;
        btn_Confirm.IsEnabled = ValidateReturnDataAndSetTaskResult();
    }

    private bool ValidateReturnDataAndSetTaskResult()
    {
        if (filter_searchbar.Text != string.Empty)
        {
            // Check if value is already present in the input list
            if (!SearchList.Any(s => s.Equals(filter_searchbar.Text, StringComparison.InvariantCulture)))
            {
                SearchList.Add(filter_searchbar.Text);
            }

            return true;
        }
        return false;
    }

    private IEnumerable<string> SearchItems(string textPart)
    {
        return SearchList.Where(e => e.Contains(textPart, StringComparison.OrdinalIgnoreCase));
    }
}