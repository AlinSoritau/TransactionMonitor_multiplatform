using CommunityToolkit.Maui.Views;
using System.Resources;
using TransactionMonitorMP.Context;
using TransactionMonitorMP.Resources.Locale;

namespace TransactionMonitorMP.UI.ExtensionModels;

public partial class ButtonsPopup : Popup
{
    private readonly TaskCompletionSource<string> _taskCompletionSource;
    private readonly ResourceManager resourceManager = new("TransactionMonitorMP.Resources.Locale.Localization", typeof(Localization).Assembly);
    private readonly Dictionary<string, string> buttonsTextAndAction = [];

    internal Task<string> ResultTask => _taskCompletionSource.Task;

    /// <summary>
    /// Creates an instance of the Buttons popup. Returns the id of the slected button text from the Localization.resx
    /// </summary>
    /// <param name="buttons">The button text ids as can be found in Localization.resx and the desired background and text color for each button.</param>
    public ButtonsPopup(IEnumerable<ButtonDetails> buttons, bool alignToBottom = false)
    {
        if (alignToBottom)
        {
            HorizontalOptions = Microsoft.Maui.Primitives.LayoutAlignment.End;
            VerticalOptions = Microsoft.Maui.Primitives.LayoutAlignment.End;
        }

        var container_buttons = new VerticalStackLayout
        {
            Spacing = 15,
            Padding = 20
        };

        foreach (var buttonDetails in buttons)
        {
            var buttonText = ResxLogic.GetStringFromResxFile(resourceManager, buttonDetails.ButtonAction);
            var button = new Button
            {
                Text = buttonText,
                FontSize = 24,
                Padding = 5,
                BackgroundColor = buttonDetails.BackgroundColor,
                TextColor = buttonDetails.TextColor
            };

            button.Clicked += OnButtonClicked;

            container_buttons.Children.Add(button);
            buttonsTextAndAction.Add(buttonText, buttonDetails.ButtonAction);
        }

        this.Content = container_buttons;

        _taskCompletionSource = new TaskCompletionSource<string>();
    }

    private void OnButtonClicked(object sender, EventArgs e)
    {
        var selectedBtn = sender as Button;
        var actionResult = buttonsTextAndAction.GetValueOrDefault(selectedBtn.Text);
        _taskCompletionSource.SetResult(actionResult);
        Close();
    }
}