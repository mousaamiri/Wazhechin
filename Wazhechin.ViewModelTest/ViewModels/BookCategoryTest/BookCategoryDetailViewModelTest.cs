using FluentAssertions;
using Moq;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.CategoryVm;
using Wazhechin.ViewModel.Wrapper;
using Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.BookCategoryTest;

public class BookCategoryDetailViewModelTest : DetailViewModelBaseTest<BookCategory, BookCategoryWrapper>
{

    #region Base Methods
    protected override DetailViewModelBase<BookCategory, BookCategoryWrapper> CreateViewModel()
    {
        return new BookCategoryDetailViewModel(
            (IBookCategoryService)ServiceMoq.Object,
            new Mock<IMessageService>().Object);
    }

    protected override BookCategory CreateMoqEntity()
    {
        return new BookCategory()
        {
            Id = DetailId,
            Title = "Test Book",
            Description = "This is a test book description.",
        };
    }
    protected override Mock<IServiceBase<BookCategory>> CreateAndSetupDataProviderMock()
    {
        var serviceMoq = new Mock<IBookCategoryService>();
        return serviceMoq.As<IServiceBase<BookCategory>>();
    }

    #endregion
    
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
    }

    [Fact]
    public async Task Should_RaiseSaveCommand_CanExecuteChanged_When_Model_Changes()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        var canExecuteChangedFired = false;
        ViewModel.SaveCommand.CanExecuteChanged += (_,_) => canExecuteChangedFired = true;

        // Act
        ViewModel.Wrapper.Title = "Changed DisplayMember";

        // Assert
        canExecuteChangedFired.Should().BeTrue();
    }

    #endregion
    
    
}