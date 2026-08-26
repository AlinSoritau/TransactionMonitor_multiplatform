#region General
//TODO IMPORTANT change version based on commit id
//TODO fix this piece of shit - no permission to create files/folders - works on Android 15
//TODO add in Settings page the ability to change the location where accounts are created
//TODO add account statistics (number of transactions, transactions per month, transactions per day etc.)
//TODO add localization for errors displayed in popups
#endregion

#region UI
//TODO fix navigation when selecting Accounts List from navigation shell
//TODO add a generic popup for displaying errors - implement at base class level - extend Content Page
//TODO UI - AccountDetailsPage.xaml - fix index resetting to 0 after a selecting a date without transactions
//TODO UI - Fix spacing for elements in Account Details View in horizontal mode
#endregion

#region Accounts
//TODO add logic to manage categories
//TODO add logic to manage notes
//TODO add sorting order, for example by Name, Id, Date last modified etc.
//TODO tie notes to a specific category, to reduce time it takes to search for a note
//TODO implement box view, for swiping left and right to change the transactions viewing date
//TODO add possibility to delete accounts
//TODO add option to change account storage folder
//TODO rework account logic - store transactions in a dictionary [date, transaction] - to help sorting and performance in AccountDetailsPage.xaml.cs, line: 24 private List<DateTime> transactionDates; - to be replaced
//TODO add possibility for cloud storage (OneDrive)
#endregion

#region Transactions


#endregion

#region Reporting
//TODO add ability to view pie chart (or bars) report for a month or year
/*Look into:
 * https://github.com/beto-rodriguez/LiveCharts2
 * https://github.com/jsuarezruiz/AlohaKit.Controls
 * https://github.com/microcharts-dotnet/Microcharts
 */
#endregion

#region Bugs
//TODO fix bug where transactions with hour different than 00:00:00 are not displayed - to reproduce, add via CSV file a transaction with a date like: 25/08/2026 01:00:00

#endregion
