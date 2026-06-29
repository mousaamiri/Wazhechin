using System.Collections.ObjectModel;
using Wazhechin.Model;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Interfaces.Book;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.Options;
using Wazhechin.ViewModel.Wrapper;

namespace Wazhechin.ViewModel.ViewModels.BookVm;

public class BookDetailViewModel : DetailViewModelBase<Book,BookWrapper>, IBookDetailViewModel
{
    #region  Fields

    private readonly ISelectItemsViewModel<Author> _selectAuthorVm;
    private readonly IWindowDialogService _winDialogService;
    private readonly IBookCategoryService _categoryService;

    #endregion

    #region Constructor

    public BookDetailViewModel(
        ISelectItemsViewModel<Author> selectAuthorVm,
        IWindowDialogService winDialogService,
        IBookCategoryService categoryService,
        IBookService serviceProvider,
        IMessageService msgService) 
        : base(serviceProvider,msgService)
    {
        _selectAuthorVm = selectAuthorVm;
        _winDialogService = winDialogService;
        _categoryService = categoryService;
    }
    #endregion

    #region Properties

    /// <summary>
    /// All categories to choose from for assigning a category to a book.
    /// These categories are loaded from the database and can be used 
    /// to populate a dropdown or selection list for the user.
    /// </summary>
    public ObservableCollection<BookCategory> BookCategories { get; private set; } = [];


    #endregion

    #region Protected Methods

    /// <inheritdoc />
    public override async Task LoadAsync(int id, bool? isEditMode = null)
    {
        var categories=await _categoryService.GetAllAsync();
        BookCategories.Clear();
        foreach (var category in categories.ToList()) BookCategories.Add(category);
        await base.LoadAsync(id, isEditMode);
    }

    /// <inheritdoc />
    protected override Book CreateNewEntity() => new() {Description="",BookAuthors=new List<BookAuthor>()}; 
    /// <inheritdoc />
    protected override bool CanSelectItem() => true;
    /// <inheritdoc />
    protected override async Task AddSelectedItems()
    {
        _selectAuthorVm.ReservedItemIds = Wrapper.BookAuthors.Select(x=>x.AuthorId).ToList();
        _winDialogService.WindowTitle = "انتخـــــــــــاب نویسنـــــــــــــده";
        _winDialogService.DataContext = _selectAuthorVm;
        await _selectAuthorVm.LoadAsync(nameof(Author.FullName));
        var result = _winDialogService.ShowListViewDialog(_selectAuthorVm);
        if (result.IsSuccess )
        {
            Wrapper.BookAuthors.Clear();
            foreach (var author in result.Value!.ToList())
            {
                var bookAuthor = new BookAuthor
                    { BookId = Wrapper.Id, Book = Wrapper.Model, Author = author, AuthorId = author.Id };
                Wrapper.BookAuthors.Add(new BookAuthorWrapper(bookAuthor));
            }
            MsgService.ShowSuccess("ثبت نویسنده جدید با موفقیت انجام شد", "ثبت نویسنده جدید");
       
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