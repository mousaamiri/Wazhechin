using FluentAssertions;
using Wazhechin.Model.Base;
using Wazhechin.ViewModel.Base;
using Xunit;

namespace Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;

public abstract class SearchableCollectionBaseTests<T> 
{
    private List<T>? _collection;
    private SearchableCollectionBase<T>? _viewModel;

    protected SearchableCollectionBaseTests()
    {
        Init();
    }

    #region Init Methods

    protected virtual void Init()
    {
        _collection = PassCollection();
        _viewModel = CreateSearchableViewModel();
    }

    protected abstract List<T> PassCollection();
    protected abstract SearchableCollectionBase<T> CreateSearchableViewModel();

    #endregion

    #region Tests

    [Fact]
    public void ViewModel_ShouldBeInitialized_Correctly()
    {
        // Assert
        _viewModel.Should().NotBeNull();
        _viewModel.Entities.Should().NotBeNull();
        _viewModel!.SearchText.Should().BeNullOrEmpty();
        _viewModel!.FilterCommand.Should().NotBeNull();
    }

    [Fact]
    public void LoadSearchableCollection_NullCollection_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _viewModel!.LoadSearchableCollection(null);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithMessage("*collection*");
    }

    [Fact]
    public void Should_Initialize_Entities_JustOneTime()
    {
        // Arrange
        var initialEntities = _viewModel!.Entities;

        // Act
        _viewModel.LoadSearchableCollection(_collection!);
        _viewModel.LoadSearchableCollection(_collection!);
        _viewModel.LoadSearchableCollection(_collection!);
        _viewModel.LoadSearchableCollection(_collection!);

        // Assert
        _viewModel.Entities.Should().HaveCount(_collection!.Count);
    }
    [Fact]
    public void LoadSearchableCollection_ValidCollection_UpdatesEntities()
    {
        // Arrange
        var collection = _collection;

        // Act
        _viewModel!.LoadSearchableCollection(collection!);

        // Assert
        _viewModel.Entities.Should().HaveCount(collection!.Count);
        _viewModel.Entities.Should().BeEquivalentTo(collection);
    }

    [Fact]
    public void SearchText_Change_RaisesPropertyChanged()
    {
        // Arrange
        var propertyChanged = false;
        _viewModel!.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(_viewModel.SearchText))
                propertyChanged = true;
        };

        // Act
        _viewModel.SearchText = "test";

        // Assert
        propertyChanged.Should().BeTrue();
    }

    #endregion
}