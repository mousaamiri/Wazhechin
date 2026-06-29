using FluentAssertions;
using Moq;
using Wazhechin.Common;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.BookVm;
using Wazhechin.ViewModel.ViewModels.Options;
using Wazhechin.ViewModel.Wrapper;
using Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.BookTest;

public class BookDetailViewModelTest : DetailViewModelBaseTest<Book, BookWrapper>
{
    private Mock<ISelectItemsViewModel<Author>>? _selectAuthorVm;
    private Mock<IWindowDialogService>? _winDialogService;
    private Mock<IBookCategoryService>? _categoryService;

    #region Base Methods
    protected override DetailViewModelBase<Book, BookWrapper> CreateViewModel()
    {
        _selectAuthorVm = new Mock<ISelectItemsViewModel<Author>>();
        _winDialogService = new Mock<IWindowDialogService>();
        _categoryService = new Mock<IBookCategoryService>();
        SetupCategoryServiceMock(_categoryService);
        var msgService = new Mock<IMessageService>();

        var vm = new BookDetailViewModel(
            _selectAuthorVm.Object,
            _winDialogService.Object,
            _categoryService.Object,
            (IBookService)ServiceMoq.Object,
            msgService.Object
        );
        return vm;
    }

    private void SetupCategoryServiceMock(Mock<IBookCategoryService> categoryService)
    {
        var bookCategories = new List<BookCategory>
        {
            new BookCategory { Id = 1, Title = "Fiction"     ,Description = "Category description"},
            new BookCategory { Id = 2, Title = "Non-Fiction" ,Description = "Category description"},
            new BookCategory { Id = 3, Title = "Science"     ,Description = "Category description"}
        };
        categoryService.Setup(x => x.GetAllAsync())
            .ReturnsAsync(bookCategories);
    }

    protected override Book CreateMoqEntity()
    {
        return new Book
        {
            Id = DetailId,
            Title = "Test Book",
            Description = "This is a test book description.",
            Isbn = "0123456789",
            BookCategoryId = 10,
            BookAuthors = [],
        };
    }
    protected override Mock<IServiceBase<Book>> CreateAndSetupDataProviderMock()
    {
        var serviceMoq = new Mock<IBookService>();
        return serviceMoq.As<IServiceBase<Book>>();
    }
    #endregion


    #region Tests

    #region Base Tests

    [Fact]
    public async Task Should_EnableSaveCommand_WhenHasSomeChanged()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        // Act
        ViewModel.Wrapper.Title = "Changed DisplayMember";
        var canExecute = ViewModel.SaveCommand.CanExecute(null);
        // Assert
        canExecute.Should().BeTrue();
        ViewModel.Wrapper.IsChanged.Should().BeTrue();
        ViewModel.Wrapper.IsValid.Should().BeTrue();

        // Arrange
        await ViewModel.LoadAsync(DetailId);
        // Act
        canExecute = ViewModel.SaveCommand.CanExecute(null);
        // Assert
        canExecute.Should().BeFalse();
        ViewModel.Wrapper.IsChanged.Should().BeFalse();
        ViewModel.Wrapper.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_RaiseSaveCommand_CanExecuteChanged_When_Model_Changes()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        bool canExecuteChangedFired = false;
        ViewModel.SaveCommand.CanExecuteChanged += (_, _) => canExecuteChangedFired = true;

        // Act
        ViewModel.Wrapper.Title = "Changed DisplayMember";

        // Assert
        Assert.True(canExecuteChangedFired);
    }

    #endregion

    #region Custom Tests

    #region Load Categories

    [Fact]
    public async Task Should_LoadBookCategories_InInitialization()
    {
        // Arrange
        ViewModel.Wrapper = new BookWrapper(new Book
        {
            Id = 0,
            Title = "New Book", Description = "Description", Isbn = "123-4567890123"
        });

        // Act
        await ViewModel.LoadAsync(0);

        // Assert
        _categoryService!.Verify(dp => dp.GetAllAsync(), Times.Once);
        Assert.NotNull(((BookDetailViewModel)ViewModel).BookCategories);
        Assert.NotEmpty(((BookDetailViewModel)ViewModel).BookCategories);
        Assert.Equal(3, ((BookDetailViewModel)ViewModel).BookCategories.Count);
        //Assert.Equal(((BookDetailViewModel)ViewModel).BookCategories[0], _categoryBookLockupItem);
    }

    [Fact]
    public async Task Should_Fill_BookCategories_JustOneTime()
    {
        // Arrange
        ViewModel.Wrapper = new BookWrapper(new Book
        {
            Id = 0,
            Title = "New Book", Description = "Description", Isbn = "123-4567890123"
        });

        // Act
        await ViewModel.LoadAsync(0);
        await ViewModel.LoadAsync(0);

        // Assert
        Assert.NotNull(((BookDetailViewModel)ViewModel).BookCategories);
        Assert.NotEmpty(((BookDetailViewModel)ViewModel).BookCategories);
        Assert.Equal(3, ((BookDetailViewModel)ViewModel).BookCategories.Count);
    }

    #endregion

    #region Select Author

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
        _winDialogService!.Setup(x=>x.ShowListViewDialog(_selectAuthorVm!.Object))
            .Returns(Result<IEnumerable<Author>>.Success(new List<Author>
            {
                new Author{FirstName = "Jon",LastName = "Done"},
                new Author{FirstName = "Tony",LastName = "Stark"}
            },""));
        _selectAuthorVm!.Setup(x => x.Limit).Returns(3);
        _selectAuthorVm!.Setup(x => x.ReservedItemIds).Returns(new List<int>());

        // Act
        ViewModel.SelectItemCommand.Execute(null);

        // Assert
        _winDialogService!.Verify(x => x.ShowListViewDialog(It.IsAny<ISelectItemsViewModel<Author>>()), Times.Once);
        _selectAuthorVm!.Verify(x => x.LoadAsync(nameof(Author.FullName)), Times.Once);
        ViewModel.Wrapper.BookAuthors.Should().HaveCount(2);
        
    }
    [Fact]
    public async Task Should_Remove_Loan_When_ReturnCommand_Executed()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        var bookAuthorToRemove = new BookAuthorWrapper(new BookAuthor() );
        ViewModel.Wrapper.BookAuthors.Add(bookAuthorToRemove);

        // Act
        ViewModel.ReturnCommand.Execute(bookAuthorToRemove);

        // Assert
        ViewModel.Wrapper.BookAuthors.Should().NotContain(bookAuthorToRemove);
    }

    #endregion
    
    #endregion

    #endregion
}