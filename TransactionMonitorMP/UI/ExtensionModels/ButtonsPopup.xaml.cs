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
    /// <param name="buttons">The button text ids as can be found in Localization.resx</param>
    public ButtonsPopup(IEnumerable<string> buttons)
	{
        var container_buttons = new VerticalStackLayout
		{
			Spacing = 15,
			Padding = 20
        };

        foreach (var buttonName in buttons)
		{
            var buttonText = ResxLogic.GetStringFromResxFile(resourceManager, buttonName);
            var button = new Button
            {
                Text = buttonText,
                FontSize = 24,
                Padding = 5
            };

            button.Clicked += OnButtonClicked;

            container_buttons.Children.Add(button);
            buttonsTextAndAction.Add(buttonText, buttonName);
        }

        this.Content = container_buttons;

        _taskCompletionSource = new TaskCompletionSource<string>();

		InitializeComponent();
	}

	private void OnButtonClicked(object sender, EventArgs e)
	{
        var selectedBtn = sender as Button;
        var result = buttonsTextAndAction.GetValueOrDefault(selectedBtn.Text);
        _taskCompletionSource.SetResult(result);
        Close();
    }
}