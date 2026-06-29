using FluentAssertions;
using Moq;
using Wazhechin.Common;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.AuthorVm;
using Wazhechin.ViewModel.ViewModels.Options;
using Wazhechin.ViewModel.Wrapper;
using Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.AuthorTest;

public class AuthorDetailViewModelTest : DetailViewModelBaseTest<Author, AuthorWrapper>
{
    private Mock<ISelectItemsViewModel<Book>>? _selectBookVm;
    private Mock<IWindowDialogService>? _winDialogService;

    #region Base Methods

    protected override DetailViewModelBase<Author, AuthorWrapper> CreateViewModel()
    {
        _selectBookVm = new Mock<ISelectItemsViewModel<Book>>();
        _winDialogService = new Mock<IWindowDialogService>();
        var vm = new AuthorDetailViewModel(
            _selectBookVm.Object,
            _winDialogService.Object,
            (IAuthorService)ServiceMoq.Object,
            new Mock<IMessageService>().Object);
        return vm;
    }

    protected override Author CreateMoqEntity()
    {
        return new Author()
        {
            Id = DetailId,
            FirstName = "John",
            LastName = "Doe",
            BookAuthors = []
        };
    }

    protected override Mock<IServiceBase<Author>> CreateAndSetupDataProviderMock()
    {
        var serviceMoq = new Mock<IAuthorService>();
        serviceMoq.Setup(dp => dp.GetByIdAsync(DetailId))
            .ReturnsAsync(MoqEntity);
        return serviceMoq.As<IServiceBase<Author>>();
    }

    #endregion

    #region Tests

    #region General Test

    [Fact]
    public async Task Should_EnableSaveCommand_WhenHasSomeChanged()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        // Act
        var canExecute = ViewModel.SaveCommand.CanExecute(null);
        // Assert
        canExecute.Should().BeFalse();

        // Arrange
        ViewModel.Wrapper.FirstName = "Changed DisplayMember";
        // Act
        canExecute = ViewModel.SaveCommand.CanExecute(null);
        // Assert
        canExecute.Should().BeTrue();
    }

    [Fact]
    public async Task Should_RaiseSaveCommand_CanExecuteChanged_When_Model_Changes()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        var canExecuteChangedFired = false;
        ViewModel.SaveCommand.CanExecuteChanged += (_, _) => canExecuteChangedFired = true;

        // Act
        ViewModel.Wrapper.LastName = "Changed DisplayMember";

        // Assert
        canExecuteChangedFired.Should().BeTrue();
    }

    #endregion

    #region Select Book

    [Fact]
    public void Should_Enable_SelectItemCommand()
    {
        // Act
        var canExecute = ViewModel.SelectItemCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeTrue();
    }

    [Fact]
    public async Task Should_AddSelectedItems_When_SelectItemCommand_Executed()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        ViewModel.Wrapper.BookAuthors.Clear();
        _winDialogService!.Setup(x => x.ShowListViewDialog(_selectBookVm!.Object))
            .Returns(Result<IEnumerable<Book>>.Success(new List<Book>
            {
                new() { Id = 1, Title = "Book 1" },
                new() { Id = 2, Title = "Book 2" }
            },""));
        _selectBookVm!.Setup(x => x.Limit).Returns(3);
        _selectBookVm!.Setup(x => x.ReservedItemIds).Returns(new List<int>());

        // Act
        ViewModel.SelectItemCommand.Execute(null);

        // Assert
        _winDialogService!.Verify(x => x.ShowListViewDialog(It.IsAny<ISelectItemsViewModel<Book>>()), Times.Once);
        _selectBookVm!.Verify(x => x.LoadAsync(nameof(Book.Title)), Times.Once);
        ViewModel.Wrapper.BookAuthors.Should().HaveCount(2);
    }

    [Fact]
    public async Task Should_Remove_Loan_When_ReturnCommand_Executed()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        var bookBookToRemove = new BookAuthorWrapper(new BookAuthor());
        ViewModel.Wrapper.BookAuthors.Add(bookBookToRemove);

        // Act
        ViewModel.ReturnCommand.Execute(bookBookToRemove);

        // Assert
        ViewModel.Wrapper.BookAuthors.Should().NotContain(bookBookToRemove);
    }

    #endregion

    #endregion
}