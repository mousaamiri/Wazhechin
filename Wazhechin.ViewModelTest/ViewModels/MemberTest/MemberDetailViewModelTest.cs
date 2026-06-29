using FluentAssertions;
using Moq;
using Wazhechin.Common;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.MemberVm;
using Wazhechin.ViewModel.ViewModels.Options;
using Wazhechin.ViewModel.Wrapper;
using Wazhechin.ViewModelTests.BaseTest.BaseViewModelTest;
using Xunit;

namespace Wazhechin.ViewModelTests.ViewModels.MemberTest;

public class MemberDetailViewModelTest : DetailViewModelBaseTest<Member, MemberWrapper>
{
    private Mock<IMemberService>? _serviceMoq;
    private MemberDetailViewModel? _vm;
    private Mock<IWindowDialogService>? _winDialogServiceMoq;
    private Mock<ISelectItemsViewModel<Book>>? _selectItemVmServiceMoq;
    
    #region Base Methods

    protected override DetailViewModelBase<Member, MemberWrapper> CreateViewModel()
    {
        _winDialogServiceMoq = new Mock<IWindowDialogService>();
        _selectItemVmServiceMoq = new Mock<ISelectItemsViewModel<Book>>();
        var msgServiceMoq = new Mock<IMessageService>();
        _vm = new MemberDetailViewModel(
            _winDialogServiceMoq.Object,
            _selectItemVmServiceMoq.Object,
            (IMemberService)ServiceMoq.Object,
            msgServiceMoq.Object);
        return _vm;
    }
    protected override Member CreateMoqEntity()
    {
        return new Member
        {
            Id = DetailId,
            FirstName = "Mousa",
            LastName = "Amiri Motlagh",
            Mobile = "09123456789",
            NationalCode = "1234567890",
            MemberAddress =
                new MemberAddress { City = "Tehran", Address = "Tehran - Azadi", PostalCode = "1234567890" },
            Loans = []
        };
    }
    protected override Mock<IServiceBase<Member>> CreateAndSetupDataProviderMock()
    {
        _serviceMoq = new Mock<IMemberService>();
        return _serviceMoq.As<IServiceBase<Member>>();
    }

    #endregion
    
    #region Tests

    #region Base Test

    #region SaveCommand Tests

    [Fact]
    public async Task Should_EnableSaveCommand_WhenHasSomeChanged()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        // Act
        ViewModel.Wrapper.FirstName = "First name changed";
        var canExecute = ViewModel.SaveCommand.CanExecute(null);
        // Assert
        canExecute.Should().BeTrue();
        ViewModel.Wrapper.IsChanged.Should().BeTrue();
        ViewModel.Wrapper.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Should_DisableSaveCommand_WhenWrapperIsInValid()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        // Act
        ViewModel.Wrapper.FirstName = string.Empty; // Invalid state
        var canExecute = ViewModel.SaveCommand.CanExecute(null);
        // Assert
        canExecute.Should().BeFalse();
    }

    [Fact]
    public async Task Should_RaiseSaveCommand_CanExecuteChanged_When_Model_Changes()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        bool canExecuteChangedFired = false;
        ViewModel.SaveCommand.CanExecuteChanged += (_, _) => canExecuteChangedFired = true;

        // Act
        ViewModel.Wrapper.FirstName = "Changed DisplayMember";

        // Assert
        Assert.True(canExecuteChangedFired);
    }
    [Fact]
    public async Task Should_SaveChanges_When_SaveCommand_Executed_WithChanges()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        ViewModel.Wrapper.FirstName = "Changed Name";
        ServiceMoq.Setup(dp => dp.SaveChangesAsync(MoqEntity))
            .ReturnsAsync(Result.Success());

        // Act
        ViewModel.SaveCommand.Execute(null);

        // Assert
        ServiceMoq.Verify(dp => dp.SaveChangesAsync(MoqEntity), Times.Once);
        Assert.False(ViewModel.Wrapper.IsChanged);
    }

    #endregion

    #region CancelCommand Tests

    [Fact]
    public async Task Should_CancelCommand_RejectChanges_When_CancelCommand_Executed()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        ViewModel.Wrapper.FirstName = "Changed Name";

        // Act
        ViewModel.CancelCommand.Execute(null);

        // Assert
        ViewModel.Wrapper.IsChanged.Should().BeFalse();
        ViewModel.Wrapper.FirstName.Should().Be(ViewModel.Wrapper.FirstNameOriginalValue);
    }

    #endregion

    #region ResetCommand Tests

    [Fact]
    public async Task Should_EnableResetCommand_When_Model_Changed()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        ViewModel.Wrapper.FirstName = "Changed Name";

        // Act
        var canExecute = ViewModel.ResetCommand.CanExecute(null);

        // Assert
        Assert.True(canExecute);
    }
    [Fact]
    public async Task Should_ResetCommand_RejectChanges_When_ResetCommand_Executed()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        ViewModel.Wrapper.FirstName = "Changed Name";

        // Act
        ViewModel.ResetCommand.Execute(null);

        // Assert
        ViewModel.Wrapper.FirstName.Should().Be(MoqEntity.FirstName);
    }

    #endregion
    #endregion

    #region Custom Tests
    [Fact]
    public async Task Should_Disable_SelectItemCommand_When_NotInEditMode()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId,false);

        // Act
        var canExecute = ViewModel.SelectItemCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeFalse();
    }
    [Fact]
    public async Task Should_Disable_SelectItemCommand_When_LoansCount_Is_3()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId, true);
        ViewModel.Wrapper.Loans.Add(new LoanWrapper(new Loan()));
        ViewModel.Wrapper.Loans.Add(new LoanWrapper(new Loan()));
        ViewModel.Wrapper.Loans.Add(new LoanWrapper(new Loan()));

        // Act
        var canExecute = ViewModel.SelectItemCommand.CanExecute(null);

        // Assert
        ViewModel.Wrapper.Loans.Count.Should().Be(3);
        canExecute.Should().BeFalse();
    }
    [Fact]
    public async Task Should_Enable_SelectItemCommand_When_LoansCount_Is_Less_Than_3_And_InEditMode()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        ViewModel.Wrapper.Loans.Add(new LoanWrapper(new Loan()));
        ViewModel.Wrapper.Loans.Add(new LoanWrapper(new Loan()));

        // Act
        var canExecute = ViewModel.SelectItemCommand.CanExecute(null);

        // Assert
        ViewModel.Wrapper.Loans.Count.Should().Be(2);
        canExecute.Should().BeTrue();
    }
    [Fact]
    public async Task Should_AddSelectedItems_When_SelectItemCommand_Executed()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        ViewModel.Wrapper.Loans.Clear();
        _winDialogServiceMoq?.Setup(x=>x.ShowListViewDialog<Book>(_selectItemVmServiceMoq!.Object))
            .Returns(Result<IEnumerable<Book>>
                .Success(new List<Book> 
                    { new Book { Id = 1, Title = "Book 1" }, new Book { Id = 2, Title = "Book 2" } },""));
        _selectItemVmServiceMoq!.Setup(x => x.Limit).Returns(3);
        _selectItemVmServiceMoq.Setup(x => x.ReservedItemIds).Returns(new List<int>());

        // Act
        ViewModel.SelectItemCommand.Execute(null);

        // Assert
        _winDialogServiceMoq!.Verify(x => x.ShowListViewDialog(It.IsAny<ISelectItemsViewModel<Book>>()), Times.Once);
        _selectItemVmServiceMoq.Verify(x => x.LoadAsync(nameof(Book.Title)), Times.Once);
        ViewModel.Wrapper.Loans.Should().HaveCount(2);
        
    }
    [Fact]
    public async Task Should_Remove_Loan_When_ReturnCommand_Executed()
    {
        // Arrange
        await ViewModel.LoadAsync(DetailId);
        var loanToRemove = new LoanWrapper(new Loan { Id = 1 });
        ViewModel.Wrapper.Loans.Add(loanToRemove);

        // Act
        ViewModel.ReturnCommand.Execute(loanToRemove);

        // Assert
        ViewModel.Wrapper.Loans.Should().NotContain(loanToRemove);
    }
    #endregion
    #endregion
}