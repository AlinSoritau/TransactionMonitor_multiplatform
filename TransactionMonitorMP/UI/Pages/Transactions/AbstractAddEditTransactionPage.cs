using CommunityToolkit.Maui.Views;
using Serilog;
using System.Resources;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.Resources.Locale;
using TransactionMonitorMP.UI.ExtensionModels;
using TransactionMonitorMP.UI.Pages.Accounts;

namespace TransactionMonitorMP.UI.Pages.Transactions
{
    public abstract class AbstractAddEditTransactionPage : ContentPage
    {
        // UI elements
        protected DatePicker datePicker;
        protected Entry categoryEntry;
        protected Button btn_changeCategory;
        protected Picker transactionTypePicker;
        protected Entry transactionAmount;
        protected Entry noteEntry;
        protected Button btn_changeNote;
        protected Label label_infoRequired;
        protected Button btn_confirm;
        protected Button btn_cancel;

        protected Account Account { get; set; }
        protected Transaction Transaction { get; set; }
        protected bool positiveTransaction = false;
        protected readonly ResourceManager resourceManager = new("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);

        public AbstractAddEditTransactionPage(Account account)
        {
            try
            {
                Log.Logger.Debug($"Initializing AddTransactionPage for account named: {account.Name}");
                Account = account;
                ConfigureElements();
                transactionTypePicker.ItemsSource = ResxLogic.GetStringsFromResxFile(resourceManager, "txt_expense", "txt_income");
                transactionTypePicker.SelectedItem = transactionTypePicker.Items.First();
                Transaction = new Transaction { Amount = 0 };
            }
            catch (Exception ex)
            {
                Log.Logger.Error($"Error initializing AddTransactionPage: {ex.Message}", ex.StackTrace);
            }
        }

        #region UI elements initialization
        protected void ConfigureElements()
        {
            // Page layout Grid
            var grid = new Grid { Padding = 15 };

            ConfigureTopPartElements(grid);
            ConfigureBottomPartElements(grid);
            this.Content = grid;
        }

        protected void ConfigureTopPartElements(Grid grid)
        {
            var topVerticalStack = new VerticalStackLayout
            {
                VerticalOptions = LayoutOptions.Start,
                Padding = 15,
                Spacing = 5
            };

            // Transaction DatePicker
            datePicker = new DatePicker
            {
                HorizontalOptions = LayoutOptions.Center
            };

            // Transaction category Combo
            var categoryCombo = new HorizontalStackLayout
            {
                HorizontalOptions = LayoutOptions.Center,
                Spacing = 10
            };

            {
                categoryEntry = new Entry
                {
                    Placeholder = ResxLogic.GetStringFromResxFile(resourceManager, "txt_category"),
                    BackgroundColor = Colors.Aquamarine,
                    MaximumWidthRequest = 250,
                    MinimumWidthRequest = 250
                };
                categoryEntry.Focused += CategoryFocused;

                btn_changeCategory = new Button
                {
                    Text = ResxLogic.GetStringFromResxFile(resourceManager, "btn_select")
                };
                btn_changeCategory.Clicked += On_changeCategoryClicked;

                categoryCombo.Children.Add(categoryEntry);
                categoryCombo.Children.Add(btn_changeCategory);
            }

            // Transaction type Picker (income/expense)
            transactionTypePicker = new Picker
            {
                MaximumWidthRequest = 150,
                HorizontalTextAlignment = TextAlignment.Center,
                Title = ResxLogic.GetStringFromResxFile(resourceManager, "txt_transactionType")
            };
            transactionTypePicker.SelectedIndexChanged += On_transactionTypeSelected;

            // Transaction amount Picker
            transactionAmount = new Entry
            {
                Placeholder = ResxLogic.GetStringFromResxFile(resourceManager, "txt_amount"),
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Numeric,
                HorizontalTextAlignment = TextAlignment.Center
            };
            transactionAmount.TextChanged += On_amountChanged;

            // Transaction note Combo
            var noteCombo = new HorizontalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Center
            };

            {
                noteEntry = new Entry
                {
                    Placeholder = ResxLogic.GetStringFromResxFile(resourceManager, "txt_transactionDetails"),
                    BackgroundColor = Colors.Aquamarine,
                    MaximumWidthRequest = 250,
                    MinimumWidthRequest = 250
                };
                noteEntry.Focused += NoteFocused;

                btn_changeNote = new Button
                {
                    Text = ResxLogic.GetStringFromResxFile(resourceManager, "btn_select"),
                };
                btn_changeNote.Clicked += On_changeNoteClicked;

                noteCombo.Children.Add(noteEntry);
                noteCombo.Children.Add(btn_changeNote);
            }

            // Add items to Top Vertical Stack
            topVerticalStack.Children.Add(datePicker);
            topVerticalStack.Children.Add(categoryCombo);
            topVerticalStack.Children.Add(transactionTypePicker);
            topVerticalStack.Children.Add(transactionAmount);
            topVerticalStack.Children.Add(noteCombo);

            grid.Children.Add(topVerticalStack);
        }

        protected void ConfigureBottomPartElements(Grid grid)
        {
            var bottomVerticalStack = new VerticalStackLayout
            {
                VerticalOptions = LayoutOptions.End,
                Spacing = 20,
                Padding = 10
            };

            label_infoRequired = new Label
            {
                IsVisible = false,
                TextColor = Colors.Red,
                Text = ResxLogic.GetStringFromResxFile(resourceManager, "wrn_missingInformation")
            };

            btn_confirm = new Button
            {
                HeightRequest = 40,
                WidthRequest = 160,
                BackgroundColor = Colors.Aquamarine,
                TextColor = Colors.DarkBlue,
                Text = ResxLogic.GetStringFromResxFile(resourceManager, "btn_confirm")
            };

            btn_cancel = new Button
            {
                HeightRequest = 40,
                WidthRequest = 160,
                BackgroundColor = Colors.Gray,
                TextColor = Colors.DarkBlue,
                Text = ResxLogic.GetStringFromResxFile(resourceManager, "btn_cancel")
            };
            btn_cancel.Clicked += On_btn_cancelClicked;

            bottomVerticalStack.Children.Add(label_infoRequired);
            bottomVerticalStack.Children.Add(btn_confirm);
            bottomVerticalStack.Children.Add(btn_cancel);

            grid.Children.Add(bottomVerticalStack);
        }
        #endregion

        // Transaction type changed
        protected void On_transactionTypeSelected(object sender, EventArgs e)
        {
            positiveTransaction = transactionTypePicker.SelectedItem.Equals(ResxLogic.GetStringFromResxFile(resourceManager, "txt_income"));
        }

        // Amount entered
        protected void On_amountChanged(object sender, TextChangedEventArgs e)
        {
            var successfulParse = double.TryParse(transactionAmount.Text, out var amount);
            if (!successfulParse)
            {
                return;
            }
            Transaction.Amount = amount;
            transactionAmount.BackgroundColor = Colors.Transparent;
        }

        // Category selected
        protected async void On_changeCategoryClicked(object sender, EventArgs e)
        {
            var pop = new ListPickComboPopup(ResxLogic.GetStringFromResxFile(resourceManager, "txt_category"), Account.Categories);
            this.ShowPopup(pop);
            categoryEntry.Text = await pop._resultTask;
            categoryEntry.BackgroundColor = Colors.Aquamarine;
        }

        // Note selected
        protected async void On_changeNoteClicked(object sender, EventArgs e)
        {
            var pop = new ListPickComboPopup(ResxLogic.GetStringFromResxFile(resourceManager, "txt_transactionDetails"), Account.Notes);
            this.ShowPopup(pop);
            noteEntry.Text = await pop._resultTask;
        }

        protected void SetTransactionDetails()
        {
            Transaction.Category = categoryEntry.Text;
            Transaction.Note = noteEntry.Text;
            Transaction.Date = datePicker.Date;
        }

        protected double GetActualTransactionAmount(double originalAmount)
        {
            if (!positiveTransaction)
            {
                return originalAmount * -1;
            }
            else
            {
                return Math.Abs(originalAmount);
            }
        }

        protected void On_btn_cancelClicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new AccountDetailsPage(Account));
        }

        protected bool ValidateEnteredData()
        {
            var validationResult = true;

            // Category validation
            if (string.IsNullOrWhiteSpace(categoryEntry.Text))
            {
                categoryEntry.BackgroundColor = Colors.Red;
                validationResult = false;
            }

            // Amount validation
            if (!double.TryParse(transactionAmount.Text, out _))
            {
                transactionAmount.BackgroundColor = Colors.Red;
                validationResult = false;
            }

            return validationResult;
        }

        protected void CategoryFocused(object sender, FocusEventArgs e)
        {
            On_changeCategoryClicked(sender, e);
        }

        protected void NoteFocused(object sender, FocusEventArgs e)
        {
            On_changeNoteClicked(sender, e);
        }
    }
}
