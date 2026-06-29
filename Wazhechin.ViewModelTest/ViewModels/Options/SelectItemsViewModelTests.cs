using FluentAssertions;
using Moq;
using Wazhechin.Model.Base;
using Wazhechin.Service.Base;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Model;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.Options;
using Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.Options;

public class TestItem : BaseEntity
{
    public string? DisplayMember { get; set; }
}

public class SelectItemsViewModelTests : SearchableCollectionBaseTests<SelectableItem<TestItem>>
  
{
    private Mock<IServiceBase<TestItem>> _serviceMock;
    private Mock<IMessageService> _messageServiceMock;
    private SelectItemsViewModel<TestItem> _viewModel;
    private List<TestItem> _entityList;

    private void Initilize()
    {
        _serviceMock = new Mock<IServiceBase<TestItem>>();
        _messageServiceMock = new Mock<IMessageService>();
        _viewModel = new SelectItemsViewModel<TestItem>(_serviceMock.Object, _messageServiceMock.Object);
        _entityList = new List<TestItem>
        {
            new TestItem { Id = 1, DisplayMember = "Item 1" },
            new TestItem { Id = 2, DisplayMember = "Item 2" },
            new TestItem { Id = 3, DisplayMember = "Item 3" }
        };
    }
    #region Base Methods

    protected override void Init()
    {
        Initilize();
        base.Init();
    }

    protected override List<SelectableItem<TestItem>> PassCollection() 
        => _entityList.Select(e => new SelectableItem<TestItem>(e, nameof(TestItem.DisplayMember))).ToList();
    protected override SearchableCollectionBase<SelectableItem<TestItem>> CreateSearchableViewModel() => _viewModel;

    #endregion

    #region Load Tests

    [Fact]
    public async Task LoadAsync_ShouldPopulateFilteredEntities()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(_entityList);

        // Act
        await _viewModel.LoadAsync(nameof(TestItem.DisplayMember));

        // Assert
        _viewModel.Entities.Should().HaveCount(_entityList.Count);
        _viewModel.Entities.Select(e => e.Entity.DisplayMember).Should().BeEquivalentTo(_entityList.Select(e => e.DisplayMember));
    }

    [Fact]
    public async Task LoadAsync_WithReservedIds_ShouldSetSelectedItems()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(_entityList);
        _viewModel.ReservedItemIds = new[] { 1, 2 };

        // Act
        await _viewModel.LoadAsync(nameof(TestItem.DisplayMember));

        // Assert
        _viewModel.SelectedItems.Should().HaveCount(2);
        _viewModel.SelectedItems.Select(i => i.Entity.Id).Should().BeEquivalentTo(new[] { 1, 2 });
        _viewModel.Entities.Where(e => e.Entity.Id == 1 || e.Entity.Id == 2).All(e => e.IsSelected).Should().BeTrue();
    }

    #endregion

    #region Filter Tests

    [Fact]
    public async Task Filter_ShouldMatchDisplayMember()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(_entityList);
        await _viewModel.LoadAsync(nameof(TestItem.DisplayMember));

        // Act
        _viewModel.SearchText = "Item 2";

        // Assert
        _viewModel.Entities.Should().HaveCount(1);
        _viewModel.Entities.Should().ContainSingle(i => i.Entity.DisplayMember == "Item 2");
    }

    [Fact]
    public async Task Filter_ShouldPreserveSelectedItems()
    {
        // Arrange
        _serviceMock.Setup(s => s.GetAllAsync()).ReturnsAsync(_entityList);
        await _viewModel.LoadAsync(nameof(TestItem.DisplayMember));
        var item = _viewModel.Entities.First();
        item.IsSelected = true;
        _viewModel.SelectedItems.Add(item);

        // Act
        _viewModel.SearchText = "Item 2";

        // Assert
        _viewModel.SelectedItems.Should().Contain(item);
        _viewModel.Entities.FirstOrDefault(i => i.Entity.Id == item.Entity.Id)?.IsSelected.Should().BeTrue();
    }

    #endregion

    #region Selection Tests

    [Fact]
    public void AddToListCommand_ShouldAddItem_WhenUnderLimit()
    {
        // Arrange
        _viewModel.Limit = 2;
        var item = new SelectableItem<TestItem>(new TestItem { Id = 1, DisplayMember = "Item 1" }, nameof(TestItem.DisplayMember));

        // Act
        _viewModel.AddToListCommand.Execute(item);

        // Assert
        _viewModel.SelectedItems.Should().HaveCount(1);
        _viewModel.SelectedItems.Should().Contain(item);
        item.IsSelected.Should().BeTrue();
    }

    [Fact]
    public void AddToListCommand_ShouldRemoveItem_WhenAlreadySelected()
    {
        // Arrange
        var item = new SelectableItem<TestItem>(new TestItem { Id = 1, DisplayMember = "Item 1" }, nameof(TestItem.DisplayMember));
        _viewModel.SelectedItems.Add(item);
        item.IsSelected = true;

        // Act
        _viewModel.AddToListCommand.Execute(item);

        // Assert
        _viewModel.SelectedItems.Should().BeEmpty();
        item.IsSelected.Should().BeFalse();
    }

    [Fact]
    public void AddToListCommand_ShouldShowError_WhenExceedingLimit()
    {
        // Arrange
        _viewModel.Limit = 1;
        var item1 = new SelectableItem<TestItem>(new TestItem { Id = 1, DisplayMember = "Item 1" }, nameof(TestItem.DisplayMember));
        var item2 = new SelectableItem<TestItem>(new TestItem { Id = 2, DisplayMember = "Item 2" }, nameof(TestItem.DisplayMember));
        _viewModel.SelectedItems.Add(item1);
        item1.IsSelected = true;

        // Act
        _viewModel.AddToListCommand.Execute(item2);

        // Assert
        _viewModel.SelectedItems.Should().HaveCount(1);
        _viewModel.SelectedItems.Should().Contain(item1);
        item2.IsSelected.Should().BeFalse();
        _messageServiceMock.Verify(m => m.ShowError(It.IsAny<string>(), It.IsAny<string>()), Times.Once());
    }

    [Fact]
    public void CanAddToList_ShouldReturnFalse_WhenExceedingLimit()
    {
        // Arrange
        _viewModel.Limit = 1;
        var item1 = new SelectableItem<TestItem>(new TestItem { Id = 1, DisplayMember = "Item 1" }, nameof(TestItem.DisplayMember));
        _viewModel.SelectedItems.Add(item1);
        var item2 = new SelectableItem<TestItem>(new TestItem { Id = 2, DisplayMember = "Item 2" }, nameof(TestItem.DisplayMember));

        // Act
        var canExecute = _viewModel.AddToListCommand.CanExecute(item2);

        // Assert
        canExecute.Should().BeFalse();
    }

    #endregion

    #region Command Tests

    [Fact]
    public void CancelCommand_Should_RaiseCloseEvent()
    {
        // Arrange
        bool closeEventRaised = false;
        _viewModel.OnRequestToCloseSelectViewModel += _ => { closeEventRaised = true; };
        _viewModel.SelectedItems.Add(new SelectableItem<TestItem>(new TestItem { Id = 1 }, nameof(TestItem.DisplayMember)));

        // Act
        _viewModel.CancelCommand.Execute(null);

        // Assert
        //_viewModel.SelectedItems.Should().BeEmpty();
        closeEventRaised.Should().BeTrue();
    }

    [Fact]
    public void SaveAndReturnCommand_ShouldRaiseCloseEvent_WithTrue()
    {
        // Arrange
        bool closeEventRaised = false;
        bool? result = null;
        _viewModel.OnRequestToCloseSelectViewModel += (r) => { closeEventRaised = true; result = r; };

        // Act
        _viewModel.SaveAndReturnCommand.Execute(null);

        // Assert
        closeEventRaised.Should().BeTrue();
        result.Should().BeTrue();
    }

    #endregion

    #region Property Tests

    [Fact]
    public void LimitWarningText_ShouldReflectLimit()
    {
        // Arrange
        _viewModel.Limit = 5;

        // Act
        var text = _viewModel.LimitWarningText;

        // Assert
        text.Should().Be("شما تنها مجاز به انتخاب 5 کتاب هستید");
    }

    [Fact]
    public void SelectedItemsText_ShouldReflectSelectedItems()
    {
        // Arrange
        var item1 = new SelectableItem<TestItem>(new TestItem { Id = 1, DisplayMember = "Item 1" }, nameof(TestItem.DisplayMember));
        var item2 = new SelectableItem<TestItem>(new TestItem { Id = 2, DisplayMember = "Item 2" }, nameof(TestItem.DisplayMember));
        _viewModel.SelectedItems.Add(item1);
        _viewModel.SelectedItems.Add(item2);

        // Act
        var text = _viewModel.SelectedItemsText;

        // Assert
        text.Should().Be("آیتم های انتخاب شده: [Item 1]، [Item 2]");
    }

    [Fact]
    public void SelectedItemsText_ShouldHandleMoreThanThreeItems()
    {
        // Arrange
        for (int i = 1; i <= 4; i++)
        {
            _viewModel.SelectedItems.Add(new SelectableItem<TestItem>(
                new TestItem { Id = i, DisplayMember = $"Item {i}" }, nameof(TestItem.DisplayMember)));
        }

        // Act
        var text = _viewModel.SelectedItemsText;

        // Assert
        text.Should().Be("آیتم های انتخاب شده: [Item 1]، [Item 2]، [Item 3] و 1 آیتم دیگر");
    }

    [Fact]
    public void GetSelectedItems_ShouldReturnCurrentSelectedItems()
    {
        // Arrange
        var item = new SelectableItem<TestItem>(new TestItem { Id = 1, DisplayMember = "Item 1" }, nameof(TestItem.DisplayMember));
        _viewModel.SelectedItems.Add(item);

        // Act
        var selectedItems = _viewModel.GetSelectedItems();

        // Assert
        selectedItems.Should().HaveCount(1);
        selectedItems.Should().Contain(item);
    }

    #endregion
}