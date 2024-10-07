using System.Resources;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Models;
using TransactionMonitorMP.Resources.Locale;

namespace TransactionMonitorMP.UI.Pages;

public abstract class AbstractAddEditAccountPage : ContentPage
{
    private readonly ResourceManager resourceManager = new("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);

    internal VerticalStackLayout pageLayout;
    internal Label fillDetails;
    internal Entry accName;
    internal Entry accDescription;
    internal Entry accTotal;
    internal Button btn_confirm;
    internal Button btn_cancel;
    internal Label validationLabel;

    public AbstractAddEditAccountPage()
    {
        pageLayout = new VerticalStackLayout
        {
            Padding = 20
        };

        ConfigureElements();

        AddElementsToLayout(pageLayout);

        SetPageContent(pageLayout);
    }

    internal void ConfigureElements()
    {
        // Require fields label
        fillDetails = new Label
        {
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Text = ResxLogic.GetStringFromResxFile(resourceManager, "txt_plsFillDetails")
        };

        // Name field
        accName = new Entry
        {
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Placeholder = ResxLogic.GetStringFromResxFile(resourceManager, "txt_addAccountName")
        };

        // Description field
        accDescription = new Entry
        {
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Placeholder = ResxLogic.GetStringFromResxFile(resourceManager, "txt_addAccountDescription")
        };

        // Initial ammount field
        accTotal = new Entry
        {
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Placeholder = ResxLogic.GetStringFromResxFile(resourceManager, "txt_initialTotal"),
            Keyboard = Keyboard.Numeric
        };

        // Confirm button
        btn_confirm = new Button
        {
            Text = ResxLogic.GetStringFromResxFile(resourceManager, "btn_confirm"),
            TextTransform = TextTransform.None,
            TextColor = Colors.DarkBlue,
            FontSize = 32,
            FontAutoScalingEnabled = true,
            BorderWidth = 1,
            Scale = 0.5,
            BackgroundColor = Colors.Aquamarine
        };
        btn_confirm.Clicked += btn_confirm_Clicked;

        // Cancel button
        btn_cancel = new Button
        {
            Text = ResxLogic.GetStringFromResxFile(resourceManager, "btn_cancel"),
            TextTransform = TextTransform.None,
            TextColor = Colors.DarkBlue,
            FontSize = 32,
            FontAutoScalingEnabled = true,
            BorderWidth = 1,
            Scale = 0.5,
            BackgroundColor = Colors.Aquamarine
        };
        btn_cancel.Clicked += btn_cancel_Clicked;

        // Warning - missing info label
        validationLabel = new Label
        {
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Text = ResxLogic.GetStringFromResxFile(resourceManager, "wrn_missingInformation"),
            TextColor = Colors.Red,
            IsVisible = false
        };
    }

    internal void AddElementsToLayout(Layout layout)
    {
        layout.Children.Add(fillDetails);
        layout.Children.Add(accName);
        layout.Children.Add(accDescription);
        layout.Children.Add(accTotal);
        layout.Children.Add(btn_confirm);
        layout.Children.Add(btn_cancel);
        layout.Children.Add(validationLabel);
    }

    internal void SetPageContent(Layout layout)
    {
        this.Content = layout;
    }

    internal virtual void btn_confirm_Clicked(object sender, EventArgs e)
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

    internal void btn_cancel_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    internal bool ValidateAccountName()
    {
        if (string.IsNullOrEmpty(accName.Text))
        {
            accName.PlaceholderColor = Colors.Red;
            accName.Placeholder = "Account name: Required*";
            return false;
        }

        return true;
    }

    internal double ValidateTotal()
    {
        if (string.IsNullOrEmpty(accTotal.Text))
        {
            return 0;
        }

        try
        {
            return double.Parse(accTotal.Text);
        }
        catch
        {
            accTotal.Text = $"Could not parse the total ammount.\nSetting the account total to 0.\nThis can be changed in the account details anytime.";
            return 0;
        }
    }
}