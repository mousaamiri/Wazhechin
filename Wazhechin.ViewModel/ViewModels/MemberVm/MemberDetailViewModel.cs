using Wazhechin.Model;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Interfaces.Member;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.Options;
using Wazhechin.ViewModel.Wrapper;

namespace Wazhechin.ViewModel.ViewModels.MemberVm;

/// <summary>
/// ViewModel for managing member details and associated book loans.
/// </summary>
public class MemberDetailViewModel : DetailViewModelBase<Member, MemberWrapper>,
    IMemberDetailViewModel
{
    #region Fields
    private readonly IWindowDialogService _windowDialogService;
    private readonly ISelectItemsViewModel<Book> _selectItemsVm;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="MemberDetailViewModel"/> class.
    /// </summary>
    /// <param name="windowDialogService">The service for displaying dialog windows.</param>
    /// <param name="selectBooksListViewModel">The ViewModel for selecting books.</param>
    /// <param name="service">The service for member operations.</param>
    /// <param name="msgService">The service for displaying messages.</param>
    public MemberDetailViewModel(
        IWindowDialogService windowDialogService,
        ISelectItemsViewModel<Book> selectBooksListViewModel,
        IMemberService service,
        IMessageService msgService)
        : base(service, msgService)
    {
        _windowDialogService = windowDialogService ?? throw new ArgumentNullException(nameof(windowDialogService));
        _selectItemsVm = selectBooksListViewModel ?? throw new ArgumentNullException(nameof(selectBooksListViewModel));
    }
    #endregion

    #region Protected Methods
    /// <inheritdoc />
    protected override Member CreateNewEntity() => new() { MemberAddress = new MemberAddress() };

    /// <inheritdoc />
    protected override bool CanSelectItem() => (IsInEditMode == null || IsInEditMode == true) && Wrapper.Model.Loans.Count < 3;

    /// <inheritdoc />
    protected override async Task AddSelectedItems()
    {
        // Configure the dialog
        _selectItemsVm.Limit = 3;//- (Wrapper?.Model?.Loans?.Count ?? 0); // Adjust limit based on current loans
        _selectItemsVm.ReservedItemIds = Wrapper.Model.Loans.Select(x => x.BookId);
        _windowDialogService.WindowTitle = "انتخاب کتاب";
        _windowDialogService.DataContext = _selectItemsVm;

        // Load books and show dialog
        await _selectItemsVm.LoadAsync(nameof(Book.Title));
        var result = _windowDialogService.ShowListViewDialog(_selectItemsVm);

        // Process selected items if dialog result is true
        if (result.IsSuccess)
        {
            Wrapper.Loans.Clear();
            foreach (var book in result.Value!.ToList())
            {
                Wrapper?.Loans.Add(new LoanWrapper(new Loan { BookId = book.Id, Book = book, MemberId = Wrapper.Id, Member = Wrapper.Model }));
            }
            MsgService.ShowSuccess("ثبت امانت جدید با موفقیت انجام شد", "ثبت امانت جدید");
        }
    }
    /// <inheritdoc />
    protected override void ReturnItem(object? obj)
    {
        if (obj is not LoanWrapper loanWrapper) return;
        Wrapper.Loans.Remove(loanWrapper);
        
    }
    #endregion
}