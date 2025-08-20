using Serilog;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.ExtensionClasses;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.UI.Pages.Accounts;

namespace TransactionMonitorMP.UI.Pages.Transactions
{
    public abstract class AbstractAddEditTransactionPage : EnhancedContentPage
    {
        // UI elements
        protected DatePicker datePicker;
        protected Entry categoryEntry;
        protected ListView categoryResultsListView;
        protected Picker transactionTypePicker;
        protected Entry transactionAmount;
        protected Entry noteEntry;
        protected ListView noteResultsListView;
        protected Label label_infoRequired;
        protected Button btn_confirm;
        protected Button btn_cancel;

        protected Account Account { get; set; }
        protected Transaction Transaction { get; set; }
        protected bool positiveTransaction = false;

        protected List<string> SearchList = new List<string>();

        public AbstractAddEditTransactionPage(Account account)
        {
            try
            {
                Log.Logger.Debug($"Initializing AddTransactionPage for account named: {account.Name}");
                Account = account;
                ConfigureElements();
                transactionTypePicker.ItemsSource = ResxLogic.GetStringsFromResxFile("txt_expense", "txt_income");
                transactionTypePicker.SelectedItem = transactionTypePicker.Items.First();
                Transaction = new Transaction { Amount = 0 };
            }
            catch (Exception ex)
            {
                LogErrorAndShowErrorPopup("Error initializing AddTransactionPage", ex);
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
            var categoryCombo = new VerticalStackLayout
            {
                HorizontalOptions = LayoutOptions.Center,
                Spacing = 10
            };

            {
                categoryEntry = new Entry
                {
                    Placeholder = ResxLogic.GetStringFromResxFile("txt_category"),
                    MaximumWidthRequest = 250,
                    MinimumWidthRequest = 250
                };
                categoryEntry.Focused += CategoryFocused;
                categoryEntry.Unfocused += CategoryUnfocused;
                categoryEntry.TextChanged += CatergoryTextChanged;

                categoryResultsListView = new ListView
                {
                    IsVisible = false,
                    HorizontalOptions = LayoutOptions.Center,
                    ItemTemplate = new DataTemplate(() =>
                    {
                        var label = new Label
                        {
                            FontSize = 16,
                            HorizontalOptions = LayoutOptions.Center
                        };
                        label.SetBinding(Label.TextProperty, ".");
                        return new ViewCell { View = label };
                    })
                };
                categoryResultsListView.ItemSelected += CategoryItemSelected;

                categoryCombo.Children.Add(categoryEntry);
                categoryCombo.Children.Add(categoryResultsListView);
            }

            // Transaction type Picker (income/expense)
            transactionTypePicker = new Picker
            {
                MaximumWidthRequest = 150,
                HorizontalTextAlignment = TextAlignment.Center,
                Title = ResxLogic.GetStringFromResxFile("txt_transactionType")
            };
            transactionTypePicker.SelectedIndexChanged += On_transactionTypeSelected;

            // Transaction amount Picker
            transactionAmount = new Entry
            {
                Placeholder = ResxLogic.GetStringFromResxFile("txt_amount"),
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                Keyboard = Keyboard.Numeric,
                HorizontalTextAlignment = TextAlignment.End,
            };
            transactionAmount.TextChanged += On_amountChanged;

            // Transaction note Combo
            var noteCombo = new VerticalStackLayout
            {
                Spacing = 10,
                HorizontalOptions = LayoutOptions.Center
            };

            {
                noteEntry = new Entry
                {
                    Placeholder = ResxLogic.GetStringFromResxFile("txt_transactionDetails"),
                    MaximumWidthRequest = 250,
                    MinimumWidthRequest = 250
                };
                noteEntry.Focused += NoteFocused;
                noteEntry.Unfocused += NoteUnfocused;
                noteEntry.TextChanged += NoteTextChanged;

                noteResultsListView = new ListView
                {
                    IsVisible = false,
                    HorizontalOptions = LayoutOptions.Center,
                    ItemTemplate = new DataTemplate(() =>
                    {
                        var label = new Label
                        {
                            FontSize = 16,
                            HorizontalOptions = LayoutOptions.Center
                        };
                        label.SetBinding(Label.TextProperty, ".");
                        return new ViewCell { View = label };
                    })
                };
                noteResultsListView.ItemSelected += NoteItemSelected;

                noteCombo.Children.Add(noteEntry);
                noteCombo.Children.Add(noteResultsListView);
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
                Spacing = 10,
                Padding = 10
            };

            label_infoRequired = new Label
            {
                IsVisible = false,
                TextColor = Colors.Red,
                Text = ResxLogic.GetStringFromResxFile("wrn_missingInformation")
            };

            btn_confirm = new Button
            {
                HeightRequest = 40,
                WidthRequest = 160,
                Text = ResxLogic.GetStringFromResxFile("btn_confirm")
            };

            btn_cancel = new Button
            {
                HeightRequest = 40,
                WidthRequest = 160,
                Style = Application.Current?.Resources["CancelButtonStyle"] as Style,
                Text = ResxLogic.GetStringFromResxFile("btn_cancel")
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
            positiveTransaction = transactionTypePicker.SelectedItem.Equals(ResxLogic.GetStringFromResxFile("txt_income"));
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
            PushNewPage(new AccountDetailsPage(Account));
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

        #region Category logic
        protected void CategoryFocused(object sender, FocusEventArgs e)
        {
            SearchList = Account.Categories;
            categoryResultsListView.IsVisible = true;
        }

        protected void CategoryUnfocused(object sender, FocusEventArgs e)
        {
            categoryResultsListView.IsVisible = false;
        }

        protected void CatergoryTextChanged(object sender, TextChangedEventArgs e)
        {
            var toSearch = categoryEntry.Text;

            UpdateListResults(categoryResultsListView, toSearch);
        }

        protected void CategoryItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            categoryEntry.Text = e.SelectedItem as string;
            categoryResultsListView.IsVisible = false;
        }
        #endregion

        #region Note logic
        protected void NoteFocused(object sender, FocusEventArgs e)
        {
            SearchList = Account.Notes;
            noteResultsListView.IsVisible = true;
        }

        protected void NoteUnfocused(object sender, FocusEventArgs e)
        {
            noteResultsListView.IsVisible = false;
        }

        protected void NoteTextChanged(object sender, TextChangedEventArgs e)
        {
            var toSearch = noteEntry.Text;

            UpdateListResults(noteResultsListView, toSearch);
        }

        protected void NoteItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            noteEntry.Text = e.SelectedItem as string;
            noteResultsListView.IsVisible = false;
        }
        #endregion

        private void UpdateListResults(ListView listView, string textToSearch)
        {
            if (textToSearch != string.Empty)
            {
                listView.IsVisible = true;
                listView.ItemsSource = SearchItems(textToSearch);
            }
            else
            {
                listView.IsVisible = false;
            }
        }

        protected List<string> SearchItems(string textPart)
        {
            return SearchList.Where(e => e.Contains(textPart, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}