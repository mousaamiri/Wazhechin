using System.ComponentModel.DataAnnotations;

namespace Wazhechin.Model;

public class BookAuthor
{
    [Required(ErrorMessage = "شناسه کتاب الزامی است.")]
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    [Required(ErrorMessage = "شناسه نویسنده الزامی است.")]
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
