using System.Runtime.InteropServices.JavaScript;
using FluentAssertions;
using Moq;
using Wazhechin.Common;
using Wazhechin.Model.Base;
using Wazhechin.Service.Base;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.Service;
using Xunit;

namespace Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;

public abstract class ListViewModelBaseTest<TEntity>:SearchableCollectionBaseTests<TEntity>
    where TEntity : BaseEntity, new()
{
    protected int SelectedEntityId = 27;
    protected Mock<IServiceBase<TEntity>> ServiceMock;
    protected string DetailViewModelName;
    protected List<TEntity> DtoList;
    protected ListViewModelBase<TEntity> Vm;

    protected Mock<IDetailViewModelFactory> DetailViewModelFactoryMock;
    
    
    protected readonly Mock<IWindowDialogService> WinDialogServiceMock = new();
    protected readonly Mock<IMessageService> MessageDialogServiceMock = new();

    protected ListViewModelBaseTest()
    {
        Initialize();
    }

    private void SetupDetailViewModelFactoryMock(Mock<IDetailViewModelFactory> detailViewModelFactoryMock)
    {
        detailViewModelFactoryMock
            .Setup(vmf => vmf.Create(It.IsAny<string>()))
            .Returns(new Mock<IDetailViewModel>().Object);
    }

    #region Init Methods

    private void Initialize()
    {
        DetailViewModelFactoryMock = new Mock<IDetailViewModelFactory>();
        SetupDetailViewModelFactoryMock(DetailViewModelFactoryMock);
        
        DetailViewModelName = GetDetailViewModelName();
        ServiceMock = CreateAndSetupDataProviderMock();
        DtoList = GetListOfEntityItems();
        ServiceMock.Setup(p => p.GetAllAsync()).ReturnsAsync(DtoList);
        
        Vm = CreateViewModel();
    }

    protected override void Init()
    {
        Initialize();
        base.Init();
    }

    protected abstract Mock<IServiceBase<TEntity>> CreateAndSetupDataProviderMock();
    protected abstract ListViewModelBase<TEntity> CreateViewModel();
    protected abstract string GetDetailViewModelName();
    protected abstract List<TEntity> GetListOfEntityItems();

    #region SearchableCollectionBaseTests Overrides
    protected override List<TEntity> PassCollection() => DtoList;
    protected override SearchableCollectionBase<TEntity> CreateSearchableViewModel() => Vm;
    #endregion
    #endregion

    #region Tests

    #region Searchable Tests

   
    #endregion

    #region Custom Tests

    [Fact]
    public async Task LoadAsync_ShouldLoadEntities()
    {
        // Act
        await Vm.LoadAsync();

        // Assert
        Vm.Entities.Should().HaveCount(DtoList.Count);
        Vm.Entities.First().Should().BeEquivalentTo(DtoList.First());
    }

    [Fact]
    public void Load_ShouldNotBeNullWhenInitialized()
    {
        // Assert
        Assert.NotNull(Vm.Entities);
    }

    [Fact]
    public async Task Load_ShouldLoadEntitiesList()
    {
        // Act
        await Vm.LoadAsync();
        // Assert
        Vm.Entities.Should().NotBeNull();
        Vm.Entities.Should().NotBeEmpty();
        Vm.Entities.Should().HaveCount(DtoList.Count);
    }

    [Fact]
    public async Task Load_ShouldFillListJustOneTime()
    {
        // Act
        await Vm.LoadAsync();
        await Vm.LoadAsync();
        await Vm.LoadAsync();
        // Assert
        Vm.Entities.Should().NotBeNull();
        Vm.Entities.Should().NotBeEmpty();
        Vm.Entities.Should().HaveCount(DtoList.Count);
    }

    [Theory]
    [InlineData("Edit", true)]
    [InlineData("Add", false)]
    [InlineData("View", false)]
    [InlineData("Delete", false)]
    public async Task Should_OpenBookDetailAndCallLoadMethodOfIt_BasedOnCommand(string commandType, bool hasId)
    {
        // Arrange
        await Vm.LoadAsync();
        var entityToAction = Vm.Entities.First().Id;


        switch (commandType)
        {
            // Act
            case "Edit":
                Vm.EditCommand.Execute(entityToAction);
                break;
            case "View":
                Vm.ViewCommand.Execute(entityToAction);
                break;
            case "Delete":
                Vm.DeleteCommand.Execute(entityToAction);
                break;
            case "Add":
                Vm.AddCommand.Execute(null);
                break;
        }

        // Assert
        switch (commandType)
        {
            case "Edit":
            case "View":
            case "Add":
                DetailViewModelFactoryMock.Verify(vmf => vmf.Create(DetailViewModelName), Times.Once);
                WinDialogServiceMock.Verify(x => x.ShowEditViewDialog(), Times.Once);
                break;
            case "Delete":
                MessageDialogServiceMock.Verify(x =>
                    x.ShowWarning(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
                break;
        }
    }

    [Fact]
    public async Task Should_OpenDetailViewModel_When_ValidId_IsPassed()
    {
        // Arrange
        await Vm.LoadAsync();

        // Act
        Vm.EditCommand.Execute(new object());
        // Assert
        DetailViewModelFactoryMock.Verify(vmf => vmf.Create(DetailViewModelName), Times.Never);

        // Act
        Vm.EditCommand.Execute(SelectedEntityId);
        // Assert
        DetailViewModelFactoryMock.Verify(vmf => vmf.Create(DetailViewModelName), Times.Once);
    }

    [Theory]
    [InlineData(true, 2, 3, 1)]
    [InlineData(false, 1, 3, 1)]
    public async Task Should_UpdateBooksList_WhenDialogResultIsTrue(bool dialogResult,
        int expectedDataProviderCallTimes, int expectedBooksCount, int expectedWindowDialogCallTimes)
    {
        // Arrange
        WinDialogServiceMock.Setup(wds => wds.ShowEditViewDialog())
            .Returns(dialogResult);
        await Vm.LoadAsync();

        // Act
        Vm.EditCommand.Execute(SelectedEntityId);

        // Assert
        WinDialogServiceMock.Verify(x=>x.ShowEditViewDialog(),Times.Exactly(expectedWindowDialogCallTimes));
        ServiceMock.Invocations.Count(inv => inv.Method.Name == nameof(IServiceBase<TEntity>.GetAllAsync)).Should().Be(expectedDataProviderCallTimes);
        Vm.Entities.Should().HaveCount(expectedBooksCount);
    }

    [Theory]
    [InlineData(MessageDialogResult.No,false,1,0)]
    [InlineData(MessageDialogResult.Yes,false,1,1,1)]
    [InlineData(MessageDialogResult.Yes,true,2,1)]
    public virtual async Task Should_UpdateBooksList_WhenDeleteCommandIsExecuted
    (
        MessageDialogResult expectedDialogResult
        ,bool expectedDeleteResult
        ,int expectedGetAllAsyncCallTimes
        ,int expectedDeleteAsyncCallTimes
        ,int expectedErrorDialogCallTimes = 0
    )
    {
        //Arrange
        // Setup message dialog service 
        MessageDialogServiceMock.Setup(msg => 
                msg.ShowWarning(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(expectedDialogResult);
        
        ServiceMock.Setup(p=>p.DeleteAsync(It.IsAny<int>()))
            .ReturnsAsync(expectedDeleteResult?Result.Success("") :Result.Failure("") );
        
        await Vm.LoadAsync();
        
        //Act
        Vm.DeleteCommand.Execute(SelectedEntityId);
        //Assert
        ServiceMock.Verify(dp => dp.GetAllAsync(), Times.Exactly(expectedGetAllAsyncCallTimes));
        ServiceMock.Verify(dp => dp.DeleteAsync(SelectedEntityId), Times.Exactly(expectedDeleteAsyncCallTimes));
        MessageDialogServiceMock.Verify(x=>
            x.ShowError(It.IsAny<string>(),It.IsAny<string>()),Times.Exactly(expectedErrorDialogCallTimes));
    }
    

    

    #endregion
    #endregion
}