using CommunityToolkit.Maui.Core;
using System.ComponentModel;
using TransactionMonitorMP.UI.ExtensionModels;

namespace TransactionMonitorMP.UI.ViewModels
{
    internal class ErrorPopupViewModel : INotifyPropertyChanged
    {
        private readonly IPopupService popupService;

        public event PropertyChangedEventHandler PropertyChanged;

        public void DisplayPopup()
        { 
            popupService.ShowPopup<ErrorPopup>();
        }
    }
}
