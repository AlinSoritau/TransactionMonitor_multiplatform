using CommunityToolkit.Maui.Views;
using TransactionMonitorMP.Context;

namespace TransactionMonitorMP.UI.ExtensionModels
{
    public class WarningPopup : Popup
    {
        private readonly TaskCompletionSource<bool> _taskCompletionSource;

        internal Task<bool> ResultTask => _taskCompletionSource.Task;

        public WarningPopup(string title, string warningText)
        {
            var containerLayout = new VerticalStackLayout
            {
                Spacing = 15,
                Padding = 20
            };

            var titleLabel = new Label
            {
                Text = title,
                FontSize = 30,
                Padding = 5,
                TextColor = Colors.DarkBlue
            };

            var warnLabel = new Label
            {
                FontSize = 24,
                Padding = 5,
                Text = warningText,
                TextColor = Colors.Red
            };

            var btn_confirm = new Button
            {
                Text = ResxLogic.GetStringFromResxFile("btn_confirm"),
                FontSize = 24,
                Padding = 5,
                BackgroundColor = Colors.PaleVioletRed,
                TextColor = Colors.DarkBlue,
                AutomationId = "confirm"
            };
            btn_confirm.Clicked += On_btn_clicked;

            var btn_cancel = new Button
            {
                Text = ResxLogic.GetStringFromResxFile("btn_cancel"),
                FontSize = 24,
                Padding = 5,
                BackgroundColor = Colors.Gray,
                TextColor = Colors.DarkBlue,
                AutomationId = "cancel"
            };
            btn_confirm.Clicked += On_btn_clicked;

            containerLayout.Children.Add(titleLabel);
            containerLayout.Children.Add(warnLabel);
            containerLayout.Children.Add(btn_confirm);
            containerLayout.Children.Add(btn_cancel);

            Content = containerLayout;

            _taskCompletionSource = new TaskCompletionSource<bool>();
        }

        private void On_btn_clicked(object sender, EventArgs e)
        {
            if (!_taskCompletionSource.Task.IsCompleted)
            {
                var confirmed = (sender as Button).GetType().GetProperty("AutomationId").GetValue(sender).ToString();
                if (confirmed.Equals("confirm"))
                {
                    _taskCompletionSource.SetResult(true);
                }
                else
                {
                    _taskCompletionSource.SetResult(false);
                }
                Close();
            }
        }
    }
}
