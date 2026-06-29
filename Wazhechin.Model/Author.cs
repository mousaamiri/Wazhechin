using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model.Base;

namespace Wazhechin.Model;
public class Author : BaseEntity
{
    public Author()
    {
        FirstName = string.Empty;
        LastName = string.Empty;
        Pseudonym = null;
    }

    public Author(Author model) : base(model.Id)
    {
        FirstName = model.FirstName;
        LastName = model.LastName;
        Pseudonym = model.Pseudonym;
    }

    [Required(ErrorMessage = "نام نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "نام باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("نام")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "نام خانوادگی نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام خانوادگی نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "نام خانوادگی باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("نام خانوادگی")]
    public string LastName { get; set; }
            
    [MaxLength(100, ErrorMessage = "تخلص نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "تخلص باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("لقب/شاخص")]
    public string? Pseudonym { get; set; }
    [DisplayName("نام کامل")]
    public string FullName => $"{FirstName} {LastName}";
    public List<BookAuthor> BookAuthors { get; set; }
}
