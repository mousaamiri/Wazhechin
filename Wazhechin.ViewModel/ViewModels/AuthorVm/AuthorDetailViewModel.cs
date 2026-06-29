using Wazhechin.Model;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Interfaces.Author;
using Wazhechin.ViewModel.Wrapper;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.Options;

namespace Wazhechin.ViewModel.ViewModels.AuthorVm;

public class AuthorDetailViewModel:DetailViewModelBase<Author,AuthorWrapper>, IAuthorDetailViewModel
{
    #region Fields
    private readonly ISelectItemsViewModel<Book> _selectBookVm;
    private readonly IWindowDialogService _winDialogService;
    #endregion
    
    #region Contructor
    /// <inheritdoc />
    public AuthorDetailViewModel(
        ISelectItemsViewModel<Book> selectBookVm,
        IWindowDialogService winDialogService,
        IAuthorService service,
        IMessageService msgService) : 
        base(service,msgService)
    {
        _selectBookVm = selectBookVm;
        _winDialogService = winDialogService;
    }
    #endregion
    #region Protected Methods

    /// <inheritdoc />
    protected override Author CreateNewEntity() => new() {BookAuthors = new List<BookAuthor>()}; 
    /// <inheritdoc />
    protected override bool CanSelectItem() => true;

    /// <inheritdoc />
    protected override async Task AddSelectedItems()
    {
        _selectBookVm.ReservedItemIds = Wrapper.BookAuthors.Select(x=>x.BookId).ToList();
        _winDialogService.WindowTitle = "انتخـــــــــــاب کتــــــــــاب";
        _winDialogService.DataContext = _selectBookVm;
        await _selectBookVm.LoadAsync(nameof(Book.Title));
        var result = _winDialogService.ShowListViewDialog(_selectBookVm);
        if (result.IsSuccess)
        {
            Wrapper.BookAuthors.Clear();
            foreach (var book in result.Value!.ToList())
            {
                var bookAuthor = new BookAuthor
                    { BookId = book.Id, Book = book, Author = Wrapper.Model, AuthorId = Wrapper.Id };
              
                Wrapper.BookAuthors.Add(new BookAuthorWrapper(bookAuthor));
            }
            MsgService.ShowSuccess("ثبت کتاب جدید با موفقیت انجام شد", "ثبت کتاب جدید");
            
        }
    }
    /// <inheritdoc />
    protected override void ReturnItem(object? obj)
    {
        if (obj is not BookAuthorWrapper bookAuthor) return;
        Wrapper.BookAuthors.Remove(bookAuthor);
    }
    #endregion
    
}