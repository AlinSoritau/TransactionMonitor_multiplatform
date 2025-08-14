namespace TransactionMonitorMP.UI.ExtensionModels
{
    public class ButtonDetails
    {
        public string ButtonAction;
        public Style ButtonStyle;

        public ButtonDetails(string buttonAction)
        {
            ButtonAction = buttonAction;
        }

        public ButtonDetails(string buttonAction, Style buttonStyle)
        {
            ButtonAction = buttonAction;
            ButtonStyle = buttonStyle;
        }
    }
}
