using FluentAssertions;
using Moq;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.ViewModels.AuthorVm;
using Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.AuthorTest;

public class AuthorListViewModelTest : ListViewModelBaseTest<Author>
{
    #region Base Methods

    protected override Mock<IServiceBase<Author>> CreateAndSetupDataProviderMock()
    {
        var mockService = new Mock<IAuthorService>();
        return mockService.As<IServiceBase<Author>>();
    }

    protected override ListViewModelBase<Author> CreateViewModel()
    {
        var vm = new AuthorListViewModel(
            DetailViewModelFactoryMock.Object,
            WinDialogServiceMock.Object,
            MessageDialogServiceMock.Object,
            (IAuthorService)ServiceMock.Object);
        return vm;
    }

    protected override string GetDetailViewModelName() => nameof(AuthorDetailViewModel);

    protected override List<Author> GetListOfEntityItems()
    {
        return new List<Author>
        {
            new Author { Id = 1, FirstName = "Mousa", LastName = "Amiri", Pseudonym = "Dev" },
            new Author { Id = 2, FirstName = "Jane", LastName = "Smith", Pseudonym = "JS" },
            new Author { Id = 3, FirstName = "Alice", LastName = "Johnson", Pseudonym = null }
        };
    }

    #endregion

    #region Search Filter Tests

    [Fact]
    public async Task Should_FilterByFirstName()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Mousa";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Mousa" && a.LastName == "Amiri");
    }

    [Fact]
    public async Task Should_FilterByLastName()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Smith";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Jane" && a.LastName == "Smith");
    }

    [Fact]
    public async Task Should_FilterByFullName()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Mousa Amiri";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Mousa" && a.LastName == "Amiri");
    }

    [Fact]
    public async Task Should_FilterByPseudonym()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Dev";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Mousa" && a.LastName == "Amiri");
    }

    [Fact]
    public async Task Should_FilterByFirstName_CaseInsensitive()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "mousa"; // حروف کوچک

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Mousa" && a.LastName == "Amiri");
    }

    [Fact]
    public async Task Should_FilterByLastName_CaseInsensitive()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "smith"; // حروف کوچک

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Jane" && a.LastName == "Smith");
    }

    [Fact]
    public async Task Should_EmptySearchText_ReturnAllItems()
    {
        // Arrange
        await Vm.LoadAsync();
        Vm.SearchText = "Jane";

        // Act
        Vm.SearchText = "";

        // Assert
        Vm.Entities.Should().HaveCount(DtoList.Count);
        Vm.Entities.Should().BeEquivalentTo(DtoList);
    }

    [Fact]
    public async Task Should_FilterByPartialMatchInFirstName()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Ja";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Jane" && a.LastName == "Smith");
    }

    [Fact]
    public async Task Should_FilterByPartialMatchInLastName()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Ami"; // اصلاح برای مطابقت با لیست جدید

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Mousa" && a.LastName == "Amiri");
    }

    [Fact]
    public async Task Should_HandleNullPseudonym()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Alice";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Alice" && a.LastName == "Johnson" && a.Pseudonym == null);
    }

    [Fact]
    public async Task Should_FilterCommand_TriggerFilterByFullName()
    {
        // Arrange
        await Vm.LoadAsync();
        Vm.SearchText = "Jane Smith";

        // Act
        Vm.FilterCommand.Execute(null);

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(a => a.FirstName == "Jane" && a.LastName == "Smith");
    }
    [Theory]
    [InlineData("Mousa", 1, "FirstName")]
    [InlineData("Smith", 1, "LastName")]
    [InlineData("Mousa Amiri", 1, "FullName")]
    [InlineData("JS", 1, "Pseudonym")]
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