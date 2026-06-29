using FluentAssertions;
using Moq;
using Wazhechin.Common;
using Wazhechin.Model.Base;
using Wazhechin.Service.Base;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Wrapper;
using Wazhechin.ViewModelTests.Extensions;
using Xunit;

namespace Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;

public abstract class DetailViewModelBaseTest<TEntity, TWrapper>
    where TEntity : BaseEntity, new()
    where TWrapper : ModelWrapper<TEntity>
{
    protected const int DetailId=12;
    protected DetailViewModelBase<TEntity, TWrapper> ViewModel;
    protected TEntity MoqEntity;
    protected Mock<IServiceBase<TEntity>> ServiceMoq;

    public DetailViewModelBaseTest()
    {
        Initialize();
    }

    #region InitMethods

    private void Initialize()
    {
        MoqEntity = CreateMoqEntity();
        ServiceMoq = CreateAndSetupDataProviderMock();
        BaseSetup();
        ViewModel = CreateViewModel();
    }

    private void BaseSetup()
    {
        ServiceMoq.Setup(dp => dp.GetByIdAsync(DetailId))
            .ReturnsAsync(MoqEntity);
    }

    protected abstract DetailViewModelBase<TEntity, TWrapper> CreateViewModel();
    protected abstract TEntity CreateMoqEntity();
    protected abstract Mock<IServiceBase<TEntity>> CreateAndSetupDataProviderMock();

    #endregion


    #region Tests

    [Theory]
    [InlineData(true)] // Add
    [InlineData(false)] // Update | View
    public async Task DetailViewModel_Should_Initialize(bool isNew)
    {
        // Arrange & Act
        await ViewModel.LoadAsync(isNew ? 0 : DetailId);
        // Assert
        ViewModel.Wrapper.Should().NotBeNull();
        ViewModel.Wrapper.Model.Should().NotBeNull();
        if (isNew)
        {
            ViewModel.Wrapper.Model.Id.Should().Be(0);
            ServiceMoq.Verify(dp => dp.GetByIdAsync(It.IsAny<int>()), Times.Never);
        }
        else
        {
            ViewModel.Wrapper.Model.Id.Should().Be(DetailId);
            ServiceMoq.Verify(dp => dp.GetByIdAsync(DetailId), Times.Once);
            ViewModel.Wrapper.Model.Should().BeEquivalentTo(MoqEntity);
        }
    }

    [Fact]
    public void Should_RaisePropertyChanged_For_Model_InLoadMethod()
    {
        // Arrange Act
        var fired = ViewModel.IsPropertyChangedFired(async void () => {await ViewModel.LoadAsync(DetailId); },
            nameof(ViewModel.Wrapper));
        //Assert
        Assert.True(fired);
    }

    #region Command Tests

    #region Save Command Tests

    [Fact]
    public async Task Should_DisableSaveCommand_WhenInitialized()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        // Act
        var canExecute = ViewModel.SaveCommand.CanExecute(null);
        // Assert
        Assert.False(canExecute);
    }
    
    [Fact]
    public async Task Should_RaiseSaveCommand_CanExecuteChanged_When_EditViewModel_Loaded()
    {
        // Arrange
        var canExecuteChangedFired = false;
        ViewModel.SaveCommand.CanExecuteChanged += (_, _) => canExecuteChangedFired = true;

        // Act
        await ViewModel.LoadAsync(DetailId);

        // Assert
        Assert.True(canExecuteChangedFired);
    }
    
    [Fact]
    public async Task Should_SaveChanges_When_SaveCommand_Executed()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        ServiceMoq.Setup(dp => dp.SaveChangesAsync(It.IsAny<TEntity>()))
            .ReturnsAsync(Result.Success());

        // Act
        ViewModel.SaveCommand.Execute(null);

        // Assert
        ServiceMoq.Verify(dp => dp.SaveChangesAsync(MoqEntity), Times.Once);
        Assert.False(ViewModel.Wrapper.IsChanged);
    }

    #endregion

    #region Cancel Command Tests

    [Fact]
    public async Task Should_CancelCommand_Execute_When_CancelCommand_IsCalled()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        bool eventFired = false;
        ViewModel.OnRequestClose += b => { eventFired = b; };

        // Act
        ViewModel.CancelCommand.Execute(null);

        // Assert
        eventFired.Should().BeTrue();
    }
    
    #endregion

    #region Reset Command Tests
    [Fact]
    public async Task Should_DisableResetCommand_WhenInitialized()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        // Act
        var canExecute = ViewModel.ResetCommand.CanExecute(null);
        // Assert
        Assert.False(canExecute);
    }
    
    #endregion
    
    #endregion


    [Theory]
    [InlineData("Cancel", true)]
    [InlineData("Save", true,true)]
    [InlineData("Save", false,false)]
    public async Task Should_FireOnRequestCloseEvent_When_Command_Executed
        (string commandType,bool expectedCloseCall,bool expectedResult = false)
    {
        // Arrange
        ServiceMoq.Setup(dp => dp.SaveChangesAsync(It.IsAny<TEntity>()))
            .ReturnsAsync(expectedResult? Result.Success("Success") : Result.Failure("Error"));

        await ViewModel.LoadAsync(DetailId);
        bool eventFired = false;
        ViewModel.OnRequestClose += b => { eventFired = b; };

        switch (commandType)
        {
            // Act
            case "Cancel":
                ViewModel.CancelCommand.Execute(null);
                break;
            case "Save":
                ViewModel.SaveCommand.Execute(null);
                break;
        }

        // Assert
        Assert.Equal(eventFired,expectedCloseCall);
    }

    #endregion
}