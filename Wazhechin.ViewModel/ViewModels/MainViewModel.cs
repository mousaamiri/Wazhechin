using System.Diagnostics;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Event;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.ViewModels.DashboardVm;
using Wazhechin.ViewModel.ViewModels.NavigationVm;

namespace Wazhechin.ViewModel.ViewModels;

public class MainViewModel : Observable, IMainViewModel
{
    private readonly IEventAggregator _eventAggregator;
    private readonly IViewModelFactory _viewModelFactory;
    private IViewModelBase _currentViewModel;

    public MainViewModel(IEventAggregator eventAggregator, IViewModelFactory viewModelFactory,
        INavigationViewModel navigationViewModel)
    {
        _eventAggregator = eventAggregator;
        
        _viewModelFactory = viewModelFactory;
        NavigationViewModel = navigationViewModel;
        CurrentViewModel = _viewModelFactory.Create(typeof(DashboardViewModel));
    }

    public void Initialize()
    {
        _eventAggregator.GetEvent<NavigationItemChangedEvent>()
            .Subscribe(OnNavigateViewModel);
    }

    private async void OnNavigateViewModel(NavigationItemChangedEventArgs args)
    {
        if (args.VmType == null) return;
        CurrentViewModel = _viewModelFactory.Create(args.VmType);
        await CurrentViewModel.LoadAsync();
    }

    //Should be a full property to refresh the UI. 
    public IViewModelBase CurrentViewModel
    {
        get => _currentViewModel;
        private set => SetProperty(ref _currentViewModel, value);
    }

    public INavigationViewModel NavigationViewModel { get; set; }

    public async Task LoadAsync()
    {
        NavigationViewModel.Load();
        Initialize();
        await CurrentViewModel.LoadAsync();
    }

}