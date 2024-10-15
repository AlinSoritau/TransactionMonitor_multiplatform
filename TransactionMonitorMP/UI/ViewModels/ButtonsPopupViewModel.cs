using CommunityToolkit.Maui.Core;
using System.ComponentModel;
using TransactionMonitorMP.UI.ExtensionModels;

namespace TransactionMonitorMP.UI.ViewModels
{
    public class ButtonsPopupViewModel : INotifyPropertyChanged
    {
        private readonly IPopupService popupService;

        public ButtonsPopupViewModel(IPopupService popupService) 
        {
            this.popupService = popupService;
        }
        
        public event PropertyChangedEventHandler PropertyChanged;

        public void DisplayPopup()
        {
            popupService.ShowPopup<ButtonsPopup>();
        }
    }
} 