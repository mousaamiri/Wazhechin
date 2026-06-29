using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model.Base;

namespace Wazhechin.Model;
[Index(nameof(Isbn), IsUnique = true)]
public class Book : BaseEntity
{
    public Book()
    {
        Title = string.Empty;
        Description = null;
        Isbn = string.Empty;
        Stock = 0;
    }

    public Book(Book model) : base(model.Id)
    {
        Title = model.Title;
        Description = model.Description;
        Isbn = model.Isbn;
        Stock = model.Stock;
        BookCategoryId = model.BookCategoryId;
    }

    [Required(ErrorMessage = "عنوان نمی‌تواند خالی باشد.")]
    [MaxLength(200, ErrorMessage = "عنوان نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "عنوان باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("عنوان")]
    public string Title { get; set; }

    [MaxLength(1000, ErrorMessage = "توضیحات نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(5, ErrorMessage = "توضیحات باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("توضیحات")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "شابک نمی‌تواند خالی باشد.")]
    [RegularExpression(@"^\d{10}|\d{13}$", ErrorMessage = "شابک باید ۱۰ یا ۱۳ رقمی باشد.")]
    [MaxLength(13, ErrorMessage = "شابک نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(10, ErrorMessage = "شابک باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("شابک")]
    public string Isbn { get; set; }

    [Required(ErrorMessage = "موجودی نمی‌تواند خالی باشد.")]
    [Range(0, int.MaxValue, ErrorMessage = "موجودی نمی‌تواند منفی باشد.")]
    [DisplayName("موجودی")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "شناسه دسته‌بندی کتاب نمی‌تواند خالی باشد.")]
    public int BookCategoryId { get; set; }

    public List<BookAuthor> BookAuthors { get; set; }

}
