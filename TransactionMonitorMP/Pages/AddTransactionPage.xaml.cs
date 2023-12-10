using System.Reflection;
using System.Resources;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.Pages;

public partial class AddTransactionPage : ContentPage
{
	private Account Account { get; set; }
    private readonly ResourceManager resourceManager = new ResourceManager("Resources.Locale.Localization", Assembly.GetExecutingAssembly());

    public AddTransactionPage(Account account)
	{
		Account = account;
        InitializeComponent();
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
}