using System.Resources;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Resources.Locale;

namespace TransactionMonitorMP.UI.Pages.Accounts;

public abstract class AbstractAddEditAccountPage : ContentPage
{
    protected readonly ResourceManager resourceManager = new("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);

    protected VerticalStackLayout pageLayout;
    protected Label fillDetails;
    protected Entry accName;
    protected Entry accDescription;
    protected Entry accTotal;
    protected Button btn_confirm;
    protected Button btn_cancel;
    protected Label validationLabel;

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

    protected void ConfigureElements()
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

    protected void AddElementsToLayout(Layout layout)
    {
        layout.Children.Add(fillDetails);
        layout.Children.Add(accName);
        layout.Children.Add(accDescription);
        layout.Children.Add(accTotal);
        layout.Children.Add(btn_confirm);
        layout.Children.Add(btn_cancel);
        layout.Children.Add(validationLabel);
    }

    protected void SetPageContent(Layout layout)
    {
        this.Content = layout;
    }

    protected void btn_cancel_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    protected bool ValidateAccountName()
    {
        if (string.IsNullOrEmpty(accName.Text))
        {
            accName.PlaceholderColor = Colors.Red;
            accName.Placeholder = "Account name: Required*";
            return false;
        }

        return true;
    }

    protected double ValidateTotal()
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