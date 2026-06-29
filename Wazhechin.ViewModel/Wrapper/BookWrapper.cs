using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model;

namespace Wazhechin.ViewModel.Wrapper;

public class BookWrapper : ModelWrapper<Book>
{
    public BookWrapper(Book model) : base(model)
    {
    }
    protected override void InitializeCollectionProperties(Book model)
    {
        if (model.BookAuthors == null)
            return;
            //throw new ArgumentException(nameof(model.BookAuthors));
        BookAuthors = new ChangeTrackingCollection<BookAuthorWrapper>(model.BookAuthors.Select(x=>new BookAuthorWrapper(x)));
        RegisterCollectionProperties(BookAuthors,model.BookAuthors);
    }
    public int Id
    {
        get => GetValue<int>();
        set => SetValue(value);
    }
    public int IdOriginalValue => GetOriginalValue<int>(nameof(Id));
    public bool IdIsChanged => GetIsChanged(nameof(Id));

    [Required(ErrorMessage = "شناسه دسته‌بندی کتاب نمی‌تواند خالی باشد.")]
    public int BookCategoryId
    {
        get => GetValue<int>();
        set => SetValue(value);
    }
    public int BookCategoryIdOriginalValue => GetOriginalValue<int>(nameof(BookCategoryId));
    public bool BookCategoryIdIsChanged => GetIsChanged(nameof(BookCategoryId));

    [Required(ErrorMessage = "عنوان نمی‌تواند خالی باشد.")]
    [MaxLength(200, ErrorMessage = "عنوان نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "عنوان باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("عنوان")]
    public string Title
    {
        get => GetValue<string>();
        set => SetValue(value);
    }

    public bool TitleIsChanged => GetIsChanged(nameof(Title));
    public string TitleOriginalValue => GetOriginalValue<string>(nameof(Title));

    [MaxLength(1000, ErrorMessage = "توضیحات نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(5, ErrorMessage = "توضیحات باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("توضیحات")]
    public string Description
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public bool DescriptionIsChanged => GetIsChanged(nameof(Description));
    public string DescriptionOriginalValue => GetOriginalValue<string>(nameof(Description));

    [Required(ErrorMessage = "شابک نمی‌تواند خالی باشد.")]
    [RegularExpression(@"^\d{10}|\d{13}$", ErrorMessage = "شابک باید ۱۰ یا ۱۳ رقمی باشد.")]
    [MaxLength(13, ErrorMessage = "شابک نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(10, ErrorMessage = "شابک باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("شابک")]
    public string Isbn
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public bool IsbnIsChanged => GetIsChanged(nameof(Isbn));
    public string IsbnOriginalValue => GetOriginalValue<string>(nameof(Isbn));

    [Required(ErrorMessage = "موجودی نمی‌تواند خالی باشد.")]
    [Range(0, int.MaxValue, ErrorMessage = "موجودی نمی‌تواند منفی باشد.")]
    [DisplayName("موجودی")]
    public int Stock
    {
        get => GetValue<int>();
        set => SetValue(value);
    }
    public bool StockIsChanged => GetIsChanged(nameof(Stock));
    public int StockOriginalValue => GetOriginalValue<int>(nameof(Stock));
    public ChangeTrackingCollection<BookAuthorWrapper> BookAuthors { get; set; }
}