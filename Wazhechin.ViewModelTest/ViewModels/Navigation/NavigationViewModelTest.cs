using Moq;
using Wazhechin.ViewModel.Base.Constants;
using Wazhechin.ViewModel.Event;
using Wazhechin.ViewModel.ViewModels.BookVm;
using Wazhechin.ViewModel.ViewModels.NavigationVm;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.Navigation;

public class NavigationViewModelTest
{
    private readonly NavigationViewModel _viewModel;
    private readonly Mock<IEventAggregator> _eventAggregatorMoq;
    private readonly Mock<NavigationItemChangedEvent> _navigationItemChangedEventMoq;

    public NavigationViewModelTest()
    {
        _navigationItemChangedEventMoq = new Mock<NavigationItemChangedEvent>();
        _eventAggregatorMoq = new Mock<IEventAggregator>();
        _eventAggregatorMoq.Setup(e => e.GetEvent<NavigationItemChangedEvent>())
            .Returns(_navigationItemChangedEventMoq.Object);
        _viewModel = new NavigationViewModel(_eventAggregatorMoq.Object);
    }
    [Fact]
    public void Load_ShouldFillNavigationItems()
    {
        // Arrange
        var expectedCount = 5;

        // Act
        _viewModel.Load();

        // Assert
        Assert.NotNull(_viewModel.NavigationItems);
        Assert.Equal(expectedCount, _viewModel.NavigationItems.Count);
    }
    [Fact]
    public void SelectedNavigationItem_ShouldTriggerNavigationItemChangedEvent()
    {
        // Arrange
        _viewModel.Load();
        var expectedType = typeof(BookListViewModel);
        var navigationItem = new NavigationItem("کتاب ها", Symbol.BookOpenSolid, expectedType);

        // Act
        _viewModel.SelectedNavigationItem = navigationItem;

        // Assert
        _navigationItemChangedEventMoq.Verify(e => 
            e.Publish(It.Is<NavigationItemChangedEventArgs>(args => args.VmType == expectedType)), Times.Once);
    }
    [Fact]
    public void SelectedNavigationItem_ShouldNotTriggerEvent_WhenSameItemSelected()
    {
        // Arrange
        _viewModel.Load();
        var navigationItem = new NavigationItem("کتاب ها", Symbol.BookOpenSolid, typeof(BookListViewModel));
        _viewModel.SelectedNavigationItem = navigationItem;

        // Act
        _viewModel.SelectedNavigationItem = navigationItem; // Select the same item again

        // Assert
        _navigationItemChangedEventMoq.Verify(e => 
            e.Publish(It.IsAny<NavigationItemChangedEventArgs>()), Times.Once());
    }
    
}