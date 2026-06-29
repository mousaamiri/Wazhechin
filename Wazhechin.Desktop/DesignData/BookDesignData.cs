using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wazhechin.Model;

namespace Wazhechin.Desktop.DesignData;

public class BookDesignData
{
    public ObservableCollection<Book> Entities { get; }

    public BookDesignData()
    {
        Entities = new ObservableCollection<Book>
        {
            new Book
            {
                Id = 1,
                Title = "شازده کوچولو",
                Description = "داستان کوتاه فلسفی اثر آنتوان دوسنت اگزوپری",
                Isbn = "9781234567897",
                Stock = 12,
                BookCategoryId = 1,
                //BookCategory = new BookCategory { Id = 1, Title = "داستان" },
                
            },
            new Book
            {
                Id = 2,
                Title = "کلیدر",
                Description = "رمان حماسی اثر محمود دولت‌آبادی",
                Isbn = "9789876543210",
                Stock = 5,
                BookCategoryId = 2,
                //BookCategory = new BookCategory { Id = 2, Title = "رمان" },
               
            },
            new Book
            {
                Id = 3,
                Title = "بیگانه",
                Description = "رمان فلسفی اثر آلبر کامو",
                Isbn = "9781122334455",
                Stock = 7,
                BookCategoryId = 1,
                //BookCategory = new BookCategory { Id = 1, Title = "داستان" },
               
            },
            new Book
            {
                Id = 4,
                Title = "سفر به مرکز زمین",
                Description = "رمان علمی-تخیلی اثر ژول ورن",
                Isbn = "9782233445566",
                Stock = 3,
                BookCategoryId = 3,
                //BookCategory = new BookCategory { Id = 3, Title = "علمی-تخیلی" },
               
            },
            new Book
            {
                Id = 5,
                Title = "کلید اسرار",
                Description = "کتاب در زمینه رمزنگاری و امنیت",
                Isbn = "9783344556677",
                Stock = 9,
                BookCategoryId = 4,
               
            }
        };
    }
}
