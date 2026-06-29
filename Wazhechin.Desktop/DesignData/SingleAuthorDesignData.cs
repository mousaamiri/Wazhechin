
using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;

namespace Wazhechin.Desktop.DesignData;

public class SingleAuthorDesignData
{
    public SingleAuthorDesignData()
    {
        var book1 = new Book
        {
            Id = 201,
            Title = "جز از کل",
            Isbn = "1111111111",
            Stock = 3,
            //BookCategory = new BookCategory { Id = 3, Title = "ادبیات معاصر" }
        };

        var book2 = new Book
        {
            Id = 202,
            Title = "سووشون",
            Isbn = "2222222222",
            Stock = 4,
           // BookCategory = new BookCategory { Id = 1, Title = "رمان" }
        };

        var author = new Author
        {
            Id = 1,
            FirstName = "زینب",
            LastName = "پرتوی",
            Pseudonym = "سپیدار",
            
        };

        Wrapper = new AuthorWrapper(author);
    }

    public AuthorWrapper Wrapper { get; }
}
