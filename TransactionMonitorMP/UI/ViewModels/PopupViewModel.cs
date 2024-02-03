using CommunityToolkit.Maui.Core;
using System.ComponentModel;
using TransactionMonitorMP.UI.ExtensionModels;

namespace TransactionMonitorMP.UI.ViewModels
{
    public class PopupViewModel : INotifyPropertyChanged
    {
        private readonly IPopupService popupService;

        public PopupViewModel(IPopupService popupService) 
        {
            this.popupService = popupService;
        }
        
        public event PropertyChangedEventHandler PropertyChanged;

        public void DisplayPopup()
        {
            popupService.ShowPopup<ListPickComboPopup>();
        }
    }
} 