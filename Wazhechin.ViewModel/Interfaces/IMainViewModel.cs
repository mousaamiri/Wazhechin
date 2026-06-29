using Wazhechin.ViewModel.ViewModels.NavigationVm;

namespace Wazhechin.ViewModel.Interfaces;

public interface IMainViewModel : IViewModelBase
{
    INavigationViewModel NavigationViewModel { get; set; }

}