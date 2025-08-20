using CommunityToolkit.Maui.Views;

namespace TransactionMonitorMP.UI.ExtensionModels
{
    public abstract class AbstractPopup : Popup
    {
        public AbstractPopup()
        {
            Style = Application.Current?.Resources["PopupStyle"] as Style;
        }
    }
}
