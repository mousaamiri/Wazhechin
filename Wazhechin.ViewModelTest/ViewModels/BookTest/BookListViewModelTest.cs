using FluentAssertions;
using Moq;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.ViewModels.BookVm;
using Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.BookTest;

public class BookListViewModelTest : ListViewModelBaseTest<Book>
{
    protected override Mock<IServiceBase<Book>> CreateAndSetupDataProviderMock()
    {
        var serviceMock = new Mock<IBookService>();
        return serviceMock.As<IServiceBase<Book>>();
    }

    protected override ListViewModelBase<Book> CreateViewModel()
    {
        var vm = new BookListViewModel(
            (IBookService)ServiceMock!.Object,
            DetailViewModelFactoryMock.Object,
            WinDialogServiceMock.Object,
            MessageDialogServiceMock.Object);
        return vm;
    }

    protected override string GetDetailViewModelName()
        => nameof(BookDetailViewModel);

    protected override List<Book> GetListOfEntityItems()
    {
           return new List<Book>
        {
            new Book { Title = "Book One", Description = "Description of book one", Stock = 10, Isbn = "1234567890", Id = 1, BookCategoryId = 1 },
            new Book { Title = "Book Two", Description = "Description of book two", Stock = 5, Isbn = "0987654321", Id = 2, BookCategoryId = 2 },
            new Book { Title = "Book Three", Description = "Description of book three", Stock = 0, Isbn = "1122334455", Id = 3, BookCategoryId = 1 }
        };
    }

    #region Search Filter Tests

    [Fact]
    public async Task Should_FilterByTitle()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Book One";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(b => b.Title == "Book One" && b.Isbn == "1234567890");
    }

    [Fact]
    public async Task Should_FilterByIsbn()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "0987654321";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(b => b.Title == "Book Two" && b.Isbn == "0987654321");
    }

    [Fact]
    public async Task Should_FilterByTitle_CaseInsensitive()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "book one"; // حروف کوچک

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(b => b.Title == "Book One" && b.Isbn == "1234567890");
    }

    [Fact]
    public async Task Should_FilterByIsbn_CaseInsensitive()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "1122334455";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(b => b.Title == "Book Three" && b.Isbn == "1122334455");
    }

    [Fact]
    public async Task Should_EmptySearchText_ReturnAllItems()
    {
        // Arrange
        await Vm.LoadAsync();
        Vm.SearchText = "Book One";

        // Act
        Vm.SearchText = "";

        // Assert
        Vm.Entities.Should().HaveCount(DtoList.Count);
        Vm.Entities.Should().BeEquivalentTo(DtoList);
    }

    [Fact]
    public async Task Should_FilterByPartialMatchInTitle()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Book";

        // Assert
        Vm.Entities.Should().HaveCount(3); 
        Vm.Entities.Should().Contain(b => b.Title == "Book One");
        Vm.Entities.Should().Contain(b => b.Title == "Book Two");
        Vm.Entities.Should().Contain(b => b.Title == "Book Three");
    }

    [Fact]
    public async Task Should_FilterByPartialMatchInIsbn()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "123456";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(b => b.Title == "Book One" && b.Isbn == "1234567890");
    }

    [Fact]
    public async Task Should_FilterCommand_TriggerFilterByTitle()
    {
        // Arrange
        await Vm.LoadAsync();
        Vm.SearchText = "Book Two";

        // Act
        Vm.FilterCommand.Execute(null);

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(b => b.Title == "Book Two" && b.Isbn == "0987654321");
    }

    [Theory]
    [InlineData("Book One", 1, "Title")]
    [InlineData("0987654321", 1, "Isbn")]
    [InlineData("Book", 3, "Title")]
    [InlineData("", 3, "All")]
    public async Task Should_FilterByProperty(string searchText, int expectedCount, string property)
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = searchText;

        // Assert
        Vm.Entities.Should().HaveCount(expectedCount);
    }

    #endregion
}