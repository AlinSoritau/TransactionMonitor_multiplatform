using CommunityToolkit.Maui.Core;
using System.ComponentModel;
using TransactionMonitorMP.UI.ExtensionModels;

namespace TransactionMonitorMP.UI.ViewModels
{
    public class WarningPopupViewModel : INotifyPropertyChanged
    {
        private readonly IPopupService popupService;

        public WarningPopupViewModel(IPopupService popupService)
        {
            this.popupService = popupService;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void DisplayPopup()
        {
            popupService.ShowPopup<WarningPopup>();
        }
    }
}