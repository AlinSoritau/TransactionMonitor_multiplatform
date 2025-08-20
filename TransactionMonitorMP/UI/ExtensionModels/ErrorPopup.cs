using TransactionMonitorMP.Context;

namespace TransactionMonitorMP.UI.ExtensionModels;
public partial class ErrorPopup : AbstractPopup
{
    /// <summary>
    /// Creates an instance of the ErrorPopup. This is used for displaying errors that occur during app actions.
    /// </summary>
    /// <param name="errorMessage">Error message, directly from the Exception object.</param>
    /// <param name="stackTrace">Error stack trace.</param>
    /// <param name="explanation">Localized explanation of the error.</param>
    public ErrorPopup(string errorMessage, string stackTrace, string explanation = null)
    {
        var containerLayout = new VerticalStackLayout
        {
            Spacing = 15,
            Padding = 20
        };

        var title = new Label
        {
            Text = ResxLogic.GetStringFromResxFile("ttl_error"),
            TextColor = Colors.Red,
            FontSize = 20
        };

        var label_errorMessage = new Label
        {
            Text = errorMessage,
            TextColor = Colors.Red,
            FontSize = 16,
            Padding = 5
        };

        var scroll_stackTrace = new ScrollView
        {
            Padding = 5,
            Content = new Label
            {
                Text = stackTrace,
                TextColor = Colors.Red,
                FontSize = 10
            },
            MaximumHeightRequest = 300
        };

        var buttonOk = new Button
        {
            Text = "OK"
        };
        buttonOk.Clicked += OnButtonOkClicked;

        containerLayout.Children.Add(title);
        containerLayout.Children.Add(label_errorMessage);
        if (!string.IsNullOrEmpty(explanation))
        {
            var label_explanation = new Label
            {
                Text = explanation,
                TextColor = Colors.Red,
                FontSize = 14,
                Padding = 5
            };
            containerLayout.Children.Add(label_explanation);
        }
        containerLayout.Children.Add(scroll_stackTrace);
        containerLayout.Children.Add(buttonOk);

        this.Content = containerLayout;
    }

    private void OnButtonOkClicked(object sender, EventArgs e)
    {
        // Close the popup when the OK button is clicked
        this.Close();
    }
}