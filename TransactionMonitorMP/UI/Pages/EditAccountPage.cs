using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.Pages
{
    public class EditAccountPage : AddAccountPage
    {
        readonly Account Account;
        readonly string InitialName;

        public EditAccountPage(Account accountToEdit) 
        {
            this.Account = accountToEdit;
            InitialName = Account.Name;
            
            accName.Text = accountToEdit.Name;
            accDescription.Text = accountToEdit.Description;
            accTotal.Text = accountToEdit.Total.ToString();

            // Change confirm button clicked action
            btn_confirm.Clicked -= btn_confirm_Clicked;
            btn_confirm.Clicked += btn_confirmEdit_Clicked;
        }

        internal void btn_confirmEdit_Clicked(object sender, EventArgs e)
        {
            if (ValidateAccountName())
            {
                Account.Name = accName.Text;
                Account.Description = accDescription.Text;
                Account.Total = ValidateTotal();

                if (Account.Name.Equals(InitialName))
                {
                    AccountsContext.UpdateAccount(Account);
                }
                else 
                {
                    AccountsContext.UpdateAccount(Account, changeFilename: true);
                }
            }

            Navigation.PushAsync(new AccountDetailsPage(Account));
        }
    }
}
