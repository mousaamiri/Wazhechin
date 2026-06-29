using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model.Base;

namespace Wazhechin.Model;


public class BookCategory : BaseEntity
{
    public BookCategory() : base()
    {
        Title = string.Empty;
        Description = null;
        Books = [];
    }

    public BookCategory(BookCategory model) : base(model.Id)
    {
        Title = model.Title;
        Description = model.Description;
        Books = model.Books ?? [];
    }

    [Required(ErrorMessage = "عنوان نمی‌تواند خالی باشد.")]
    [MaxLength(100, ErrorMessage = "عنوان نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "عنوان باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("عنوان")]
    public string Title { get; set; }

    [MaxLength(500, ErrorMessage = "توضیحات نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(10, ErrorMessage = "توضیحات باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("توضیحات")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "لیست کتاب‌ها نمی‌تواند خالی باشد.")]
    public List<Book> Books { get; set; }
}