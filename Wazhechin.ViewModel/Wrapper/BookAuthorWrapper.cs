using System.ComponentModel.DataAnnotations;
using Wazhechin.Model;

namespace Wazhechin.ViewModel.Wrapper
{
    public class BookAuthorWrapper : ModelWrapper<BookAuthor>
    {
        public BookAuthorWrapper(BookAuthor model) : base(model)
        {
        }
        [Required(ErrorMessage = "شناسه نویسنده الزامی است.")]
        public int AuthorId
        {
            get => GetValue<int>();
            set => SetValue(value);
        }
        [Required(ErrorMessage = "شناسه کتاب الزامی است.")]
        public int BookId
        {
            get => GetValue<int>();
            set => SetValue(value);
        }        
        public Book Book
        {
            get => GetValue<Book>();
            set => SetValue(value);
        }
        public Author Author
        {
            get => GetValue<Author>();
            set => SetValue(value);
        }
    }
}
