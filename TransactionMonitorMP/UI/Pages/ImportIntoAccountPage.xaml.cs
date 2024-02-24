using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.Pages;

public partial class ImportIntoAccountPage : ContentPage
{
	Account Account { get; set; }

	public ImportIntoAccountPage(Account account)
	{
		Account = account;
		InitializeComponent();
	}
}