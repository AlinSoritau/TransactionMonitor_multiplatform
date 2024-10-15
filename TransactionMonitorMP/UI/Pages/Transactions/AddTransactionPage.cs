using Serilog;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.UI.Pages.Accounts;

namespace TransactionMonitorMP.UI.Pages.Transactions
{
    public class AddTransactionPage : AbstractAddEditTransactionPage
    {
        public AddTransactionPage(Account account) : base(account)
        {
            Title = ResxLogic.GetStringFromResxFile("ttl_addTransaction");
            btn_confirm.Clicked += On_btn_addClicked;
        }

        // Confirmation button - validate and add transaction
        protected void On_btn_addClicked(object sender, EventArgs e)
        {
            if (!ValidateEnteredData())
            {
                label_infoRequired.IsVisible = true;
            }
            else
            {
                if (!positiveTransaction)
                {
                    Transaction.Amount = GetActualTransactionAmount(Transaction.Amount);
                }
                else
                {
                    Transaction.Amount = GetActualTransactionAmount(Transaction.Amount);
                }

                try
                {
                    SetTransactionDetails();
                    Account.AddTransaction(Transaction);
                    AccountsContext.UpdateAccount(Account);
                    Navigation.PushAsync(new AccountDetailsPage(Account));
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
