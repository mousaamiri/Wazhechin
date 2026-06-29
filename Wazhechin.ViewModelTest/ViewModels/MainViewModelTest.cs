using Moq;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Event;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.Interfaces.Book;
using Wazhechin.ViewModel.ViewModels;
using Wazhechin.ViewModel.ViewModels.BookVm;
using Wazhechin.ViewModel.ViewModels.DashboardVm;
using Wazhechin.ViewModel.ViewModels.NavigationVm;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels;

public class MainViewModelTest
{
	private readonly Mock<INavigationViewModel> _navigationViewModelMoq;
	private readonly MainViewModel _viewModel;
	private Mock<IDashboardViewModel> _dashboardViewModelMoq;
	private readonly Mock<IEventAggregator> _evenAggregatorMoq;
	private readonly NavigationItemChangedEvent _menuItemChangedEvent;
	
	private Mock<IBookListViewModel> _bookListViewModelMoq;

	public MainViewModelTest()
	{

		_menuItemChangedEvent = new NavigationItemChangedEvent();
		_evenAggregatorMoq = new Mock<IEventAggregator>();
		_evenAggregatorMoq.Setup(x => x.GetEvent<NavigationItemChangedEvent>())
			.Returns(_menuItemChangedEvent);

		var vmCreatorMoq = new Mock<IViewModelFactory>();
		SetupViewModelCreator(vmCreatorMoq);
		
		_navigationViewModelMoq = new Mock<INavigationViewModel>();
		
		
		_viewModel = new MainViewModel(_evenAggregatorMoq.Object,
			vmCreatorMoq.Object,
			_navigationViewModelMoq.Object);
	}
	private void SetupViewModelCreator(Mock<IViewModelFactory> vmCreatorMoq)
	{
		_bookListViewModelMoq = new Mock<IBookListViewModel>();
		_dashboardViewModelMoq = new Mock<IDashboardViewModel>();
		
		vmCreatorMoq.Setup(vm => vm.Create(typeof(BookListViewModel)))
			.Returns(_bookListViewModelMoq.Object);

		vmCreatorMoq.Setup(vm => vm.Create(typeof(DashboardViewModel)))
			.Returns(_dashboardViewModelMoq.Object);

	}

	#region Tests

	[Fact]
	public void Load_ShouldCallNavigationMenuViewModelLoadMethod()
	{
		// Act
		_viewModel.LoadAsync();

		// Assert
		Assert.NotNull(_viewModel.NavigationViewModel);
		_navigationViewModelMoq.Verify(nvm => nvm.Load(), Times.Once());
	}
	[Fact]
	public void Should_CurrentViewModel_NotBeNull_WhenInitialized()
	{
		// Assert
		Assert.NotNull(_viewModel.CurrentViewModel);
		Assert.IsAssignableFrom<IDashboardViewModel>(_viewModel.CurrentViewModel);
	}

	[Fact]
	public void Should_SubscribeToMenuItemChangedEvent_AfterLoad()
	{
		//Arrange
		_viewModel.LoadAsync();
		//Fact
		_menuItemChangedEvent.Publish(new NavigationItemChangedEventArgs(typeof(DashboardViewModel)));
		// Assert
		_evenAggregatorMoq.Verify(ea => ea.GetEvent<NavigationItemChangedEvent>(), Times.Once());
	}
	
	[Fact]
	public void Should_SwitchBetweenViewModels_WhenMenuItemSelected()
	{
		// Arrange
		_viewModel.LoadAsync();
		//Act
		_menuItemChangedEvent.Publish(new NavigationItemChangedEventArgs(typeof(DashboardViewModel)));
		// Assert
		Assert.IsAssignableFrom<IDashboardViewModel>( _viewModel.CurrentViewModel);

		// Act
		_menuItemChangedEvent.Publish(new NavigationItemChangedEventArgs(typeof(BookListViewModel)));
		// Assert
		Assert.IsAssignableFrom<IBookListViewModel>( _viewModel.CurrentViewModel);

		// Act
		_menuItemChangedEvent.Publish(new NavigationItemChangedEventArgs(typeof(DashboardViewModel)));
		// Assert
		Assert.IsAssignableFrom<IDashboardViewModel>( _viewModel.CurrentViewModel);
	}

	[Fact]
	public void Should_CallLoadMethodOfCurrentVieModel_WhenMenuItemSelected()
	{
		// Arrange
		_viewModel.LoadAsync();
		// Act
		_menuItemChangedEvent.Publish(new NavigationItemChangedEventArgs(typeof(BookListViewModel)));
		// Assert
		_bookListViewModelMoq.Verify(bl => bl.LoadAsync(), Times.Once());
		
		// Act
		_menuItemChangedEvent.Publish(new NavigationItemChangedEventArgs(typeof(DashboardViewModel)));
		// Assert
		_dashboardViewModelMoq.Verify(bl => bl.LoadAsync(), Times.Once());
	}

	#endregion
}