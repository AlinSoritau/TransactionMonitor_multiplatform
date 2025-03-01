using TransactionMonitorMP.Context;
using TransactionMonitorMP.ExtensionClasses;
using TransactionMonitorMP.Models;

namespace TransactionMonitorMP.UI.Pages.Accounts
{
    public class AccountsListPage : EnhancedContentPage
    {
        protected VerticalStackLayout pageLayout;
        protected Label noAccounts_label;
        protected Button btn_addAccount;
        protected ListView accountsList;

        public AccountsListPage()
        {

        }

        protected override void OnAppearing()
        {
            Title = ResxLogic.GetStringFromResxFile("ttl_accList");
            pageLayout = new VerticalStackLayout
            {
                Padding = 25
            };

            ConfigureMinimumRequiredElements();

            if (AccountsContext.Accounts.Count == 0)
            {
                noAccounts_label.IsVisible = true;
            }
            else
            {
                ConfigureElements();
            }

            AddElementsToLayout();

            SetPageContent();
        }

        protected void ConfigureMinimumRequiredElements()
        {
            // Configure no accounts label
            noAccounts_label = new Label
            {
                FontSize = 24,
                IsVisible = false,
                Text = ResxLogic.GetStringFromResxFile("txt_noAccountsAdded")
            };

            // Configure add account button
            btn_addAccount = new Button
            {
                Text = ResxLogic.GetStringFromResxFile("btn_addAccount"),
                TextColor = Colors.DarkBlue,
                TextTransform = TextTransform.None,
                FontSize = 28,
                BorderColor = Colors.PaleVioletRed,
                BackgroundColor = Colors.Aquamarine,
                FontAutoScalingEnabled = true,
                Scale = 0.5
            };
            btn_addAccount.Clicked += btn_addAccount_Clicked;
        }

        protected void ConfigureElements()
        {
            // Configure accounts list
            accountsList = new ListView
            {
                ItemsSource = AccountsContext.Accounts,
                HorizontalOptions = LayoutOptions.Center,
                ItemTemplate = new DataTemplate(() =>
                {
                    var accountName = new Label();
                    accountName.SetBinding(Label.TextProperty, "Name");

                    var accountDescription = new Label();
                    accountDescription.SetBinding(Label.TextProperty, "Description");

                    var accountTotal = new Label();
                    accountTotal.SetBinding(Label.TextProperty, new Binding("Total", converter: new DoubleToStringConverter()));

                    return new ViewCell
                    {
                        View = new HorizontalStackLayout
                        {
                            Children =
                            {
                                new StackLayout
                                {
                                    MinimumWidthRequest = 125,
                                    Children = 
                                    {
                                        accountName,
                                        accountTotal
                                    }
                                },
                                accountDescription
                            }
                        }
                    };
                })
            };
            accountsList.ItemTapped += loadAccountDetailsPage;
        }

        protected void AddElementsToLayout()
        {
            pageLayout.Children.Add(noAccounts_label);

            if (accountsList != null)
            {
                pageLayout.Add(accountsList);
            }

            pageLayout.Add(btn_addAccount);
        }

        protected void SetPageContent()
        {
            this.Content = pageLayout;
        }

        private void btn_addAccount_Clicked(object sender, EventArgs e)
        {
            PushNewPage(new AddAccountPage());
        }

        private void loadAccountDetailsPage(object sender, ItemTappedEventArgs e)
        {
            PushNewPage(new AccountDetailsPage(e.Item as Account));
        }
    }
}
