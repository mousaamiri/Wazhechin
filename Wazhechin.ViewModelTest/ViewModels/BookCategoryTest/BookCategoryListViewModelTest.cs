using FluentAssertions;
using Moq;
using Wazhechin.Common;
using Wazhechin.Model;
using Wazhechin.Model.Dto;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.Interfaces.Category;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.CategoryVm;
using Wazhechin.ViewModelTests.BaseTest;
using Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.BookCategoryTest;

public class BookCategoryListViewModelTest : ListViewModelBaseTest<BookCategory>
{
    private Mock<IBookCategoryService> _serviceMock;

    #region Base Methods
    
    protected override Mock<IServiceBase<BookCategory>> CreateAndSetupDataProviderMock()
    {
         _serviceMock = new Mock<IBookCategoryService>();
        return _serviceMock.As<IServiceBase<BookCategory>>();
    }

    protected override ListViewModelBase<BookCategory> CreateViewModel()
    {
        var vm = new BookCategoryListViewModel(
            DetailViewModelFactoryMock.Object, 
            WinDialogServiceMock.Object,
            (IBookCategoryService)ServiceMock!.Object
            ,MessageDialogServiceMock.Object);
        return vm;
    }

    protected override string GetDetailViewModelName() => nameof(BookCategoryDetailViewModel);

    protected override List<BookCategory> GetListOfEntityItems()
    {
        var list = new List<BookCategory>
        {
            new BookCategory { Id = 1, Title = "Fiction", Description = "Some Description of book category" },
            new BookCategory { Id = 2, Title = "Science", Description = "Some Description of book category" },
            new BookCategory { Id = 3, Title = "History", Description = null }
        };
        return list;
    }
    #endregion
    
    #region Search Filter Tests

    [Fact]
    public async Task Should_FilterByTitle()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Fiction";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(c => c.Title == "Fiction" && c.Description == "Some Description of book category");
    }

    [Fact]
    public async Task Should_FilterByDescription()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Some Description";

        // Assert
        Vm.Entities.Should().HaveCount(2);
        Vm.Entities.Should().Contain(c => c.Title == "Fiction");
        Vm.Entities.Should().Contain(c => c.Title == "Science");
    }

    [Fact]
    public async Task Should_FilterByTitle_CaseInsensitive()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "fiction"; // حروف کوچک

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(c => c.Title == "Fiction" && c.Description == "Some Description of book category");
    }

    [Fact]
    public async Task Should_FilterByDescription_CaseInsensitive()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "some description"; // حروف کوچک

        // Assert
        Vm.Entities.Should().HaveCount(2);
        Vm.Entities.Should().Contain(c => c.Title == "Fiction");
        Vm.Entities.Should().Contain(c => c.Title == "Science");
    }

    [Fact]
    public async Task Should_EmptySearchText_ReturnAllItems()
    {
        // Arrange
        await Vm.LoadAsync();
        Vm.SearchText = "Fiction";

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
        Vm.SearchText = "Sci";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(c => c.Title == "Science");
    }

    [Fact]
    public async Task Should_FilterByPartialMatchInDescription()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "Description";

        // Assert
        Vm.Entities.Should().HaveCount(2);
        Vm.Entities.Should().Contain(c => c.Title == "Fiction");
        Vm.Entities.Should().Contain(c => c.Title == "Science");
    }

    [Fact]
    public async Task Should_HandleNullDescription()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.SearchText = "History";

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(c => c.Title == "History" && c.Description == null);
    }

    [Fact]
    public async Task Should_FilterCommand_TriggerFilterByTitle()
    {
        // Arrange
        await Vm.LoadAsync();
        Vm.SearchText = "Science";

        // Act
        Vm.FilterCommand.Execute(null);

        // Assert
        Vm.Entities.Should().HaveCount(1);
        Vm.Entities.Should().ContainSingle(c => c.Title == "Science");
    }

    [Theory]
    [InlineData("Fiction", 1, "Title")]
    [InlineData("Some Description", 2, "Description")]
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
    #region Tests
    [Theory]
    [InlineData(MessageDialogResult.Yes,2,true,2,1 ,1)]
    [InlineData(MessageDialogResult.No,3,true,1,0  ,0)]
    [InlineData(MessageDialogResult.Yes,2,false,1,1,1)]
    [InlineData(MessageDialogResult.No,3,false,1,0 ,0)]
    
    public async Task Should_CheckIfCategoryReferencedByBooks_AndShowMessage(
        MessageDialogResult dialogResult, int expectedCategories,bool hasReference,int expectedDialogServiceCall,
        int expectedDeleteCall,int expectedHasReferenceCall = 1)
    {
        //Arrange
        _serviceMock.Setup(b => b.HasReferencedByAnyBookAsync(It.IsAny<int>()))
            .ReturnsAsync(hasReference);
        
        _serviceMock.Setup(x=>x.DeleteAsync(It.IsAny<int>()))
            .ReturnsAsync(Result.Success("Deleted successfully"));
        
        MessageDialogServiceMock.Setup(ds => 
                ds.ShowWarning( It.IsAny<string>(),It.IsAny<string>()))
            .ReturnsAsync(dialogResult);
        
        
         await Vm.LoadAsync();
        var categoryToRemove = Vm.Entities.First();
         
         //Act
         if (dialogResult == MessageDialogResult.Yes)
         {
             DtoList.Remove(categoryToRemove);
             ServiceMock.Setup(dp => dp.GetAllAsync())
                 .ReturnsAsync(DtoList);
         }
         Vm.DeleteCommand.Execute(categoryToRemove.Id);
         
         //Assert
         Assert.Equal(Vm.Entities.Count,expectedCategories);
         _serviceMock.Verify(dp=>dp.HasReferencedByAnyBookAsync(categoryToRemove.Id),Times.Exactly(expectedHasReferenceCall));
         _serviceMock.Verify(dp=>dp.DeleteAsync(categoryToRemove.Id),Times.Exactly(expectedDeleteCall));
         MessageDialogServiceMock.Verify(ds
                 =>ds.ShowWarning( It.IsAny<string>(),It.IsAny<string>())
             ,Times.Exactly(expectedDialogServiceCall));

    }
    
    #endregion

}