using Serilog;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.UI.Pages.Accounts;

namespace TransactionMonitorMP.UI.Pages.Transactions
{
    public class EditTransactionPage : AbstractAddEditTransactionPage
    { 
        public EditTransactionPage(Account account, Transaction transactionToEdit) : base(account)
        {
            Title = ResxLogic.GetStringFromResxFile("ttl_editTransaction");
            Transaction = new Transaction(transactionToEdit);

            datePicker.Date = Transaction.Date;
            categoryEntry.Text = Transaction.Category;

            transactionTypePicker.SelectedItem = Transaction.Amount < 0 ? transactionTypePicker.Items[0] : transactionTypePicker.Items[1];
            transactionAmount.Text = Math.Abs(Transaction.Amount).ToString();

            noteEntry.Text = Transaction.Note;

            btn_confirm.Clicked += On_btn_editClicked;
        }

        private void On_btn_editClicked(object sender, EventArgs e)
        {
            if (!ValidateEnteredData())
            {
                label_infoRequired.IsVisible = true;
            }
            else
            {
                try
                {
                    SetTransactionDetails();
                    Transaction.Amount = GetActualTransactionAmount(Convert.ToDouble(transactionAmount.Text));
                    Account.EditTransaction(Transaction);
                    AccountsContext.UpdateAccount(Account);
                    PushNewPage(new AccountDetailsPage(Account));
                    Log.Logger.Debug("Successfully added transaction.");
                }
                catch (Exception ex)
                {
                    Log.Logger.Error($"Error while adding transaction: {ex.Message}", ex.StackTrace);
                }
            }
        }
    }
}
