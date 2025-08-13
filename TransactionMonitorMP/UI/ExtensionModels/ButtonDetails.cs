namespace TransactionMonitorMP.UI.ExtensionModels
{
    public class ButtonDetails
    {
        public string ButtonAction;
        public Color BackgroundColor;
        public Color TextColor;
        public Style ButtonStyle;

        public ButtonDetails(string buttonAction)
        {
            ButtonAction = buttonAction;
        }

        public ButtonDetails(string buttonAction, Color backgroundColor, Color textColor) 
        {
            ButtonAction = buttonAction;
            BackgroundColor = backgroundColor;
            TextColor = textColor;
        }

        public ButtonDetails(string buttonAction, Style buttonStyle)
        {
            ButtonAction = buttonAction;
            ButtonStyle = buttonStyle;
        }
    }
}
