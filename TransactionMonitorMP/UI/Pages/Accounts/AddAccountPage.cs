using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.Pages.Accounts
{
    public class AddAccountPage : AbstractAddEditAccountPage
    {
        public AddAccountPage() 
        {
            Title = ResxLogic.GetStringFromResxFile("ttl_addAcc");
            btn_confirm.Clicked += btn_confirm_Clicked;
        }

        private void btn_confirm_Clicked(object sender, EventArgs e)
        {
            if (ValidateAccountName())
            {
                var _account = new Account
                {
                    Name = accName.Text,
                    Total = ValidateTotal(),
                    Description = accDescription.Text,
                };

                AccountsContext.UpdateAccount(_account);
                Navigation.PushAsync(new AccountsListPage());
            }
        }
    }
}
