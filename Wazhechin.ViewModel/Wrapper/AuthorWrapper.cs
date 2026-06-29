using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model;

namespace Wazhechin.ViewModel.Wrapper;

public class AuthorWrapper : ModelWrapper<Author>
{
    public AuthorWrapper(Author model) : base(model)
    {
    }

    protected override void InitializeCollectionProperties(Author model)
    {
        if (model.BookAuthors == null)
            throw new ArgumentException(nameof(model.BookAuthors));
        BookAuthors = new ChangeTrackingCollection<BookAuthorWrapper>(model.BookAuthors.Select(x=>new BookAuthorWrapper(x)));
        RegisterCollectionProperties(BookAuthors,model.BookAuthors);
    }

    public int Id{
        get=>GetValue<int>();
        set=>SetValue(value);
    }
    public int IdOriginalValue=>GetOriginalValue<int>(nameof(Id));
    public bool IdIsChanged=>GetIsChanged(nameof(Id));

    [Required(ErrorMessage = "نام نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "نام باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("نام")]
    public string FirstName
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public string FirstNameOriginalValue => GetOriginalValue<string>(nameof(FirstName));
    public bool FirstNameIsChanged => GetIsChanged(nameof(FirstName));

    [Required(ErrorMessage = "نام خانوادگی نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام خانوادگی نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "نام خانوادگی باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("نام خانوادگی")]
    public string LastName
    {
        get => GetValue<string>();
        set=> SetValue(value);
    }
    public string LastNameOriginalValue => GetOriginalValue<string>(nameof(LastName));
    public bool LastNameIsChanged => GetIsChanged(nameof(LastName));

    [DisplayName("نام کامل")]
    public string FullName
    {
        get => GetValue<string>();
    }
    public string FullNameOriginalValue => GetOriginalValue<string>(nameof(FullName));
    public bool FullNameIsChanged => GetIsChanged(nameof(FullName));

    [MaxLength(100, ErrorMessage = "تخلص نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "تخلص باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("لقب/شاخص")]
    public string? Pseudonym
    {
        get => GetValue<string?>();
        set => SetValue(value);
    }
    public string? PseudonymOriginalValue => GetOriginalValue<string?>(nameof(Pseudonym));
    public bool PseudonymIsChanged => GetIsChanged(nameof(Pseudonym));
    public ChangeTrackingCollection<BookAuthorWrapper> BookAuthors { get; set; }
}