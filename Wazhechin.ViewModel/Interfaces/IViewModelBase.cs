using System.ComponentModel;

namespace Wazhechin.ViewModel.Interfaces;

public interface IViewModelBase:INotifyPropertyChanged
{
    Task LoadAsync();
}