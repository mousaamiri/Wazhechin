using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wazhechin.Model;
namespace Wazhechin.Desktop.DesignData;

public class BookCategoryDesignData
{
    public ObservableCollection<BookCategory> Entities { get; }

    public BookCategoryDesignData()
    {
        Entities = new ObservableCollection<BookCategory>
        {
            new BookCategory
            {
                Id = 1,
                Title = "داستان",
                Description = "کتاب‌های داستانی و رمان‌ها",
                Books = new List<Book>
                {
                    new Book
                    {
                        Id = 1,
                        Title = "شازده کوچولو",
                        Isbn = "9781234567897",
                        Stock = 12,
                        Description = "داستان کوتاه فلسفی اثر آنتوان دوسنت اگزوپری",
                        BookCategoryId = 1,
                        
                    },
                    new Book
                    {
                        Id = 3,
                        Title = "بیگانه",
                        Isbn = "9781122334455",
                        Stock = 7,
                        Description = "رمان فلسفی اثر آلبر کامو",
                        BookCategoryId = 1,
                       
                    }
                }
            },
            new BookCategory
            {
                Id = 2,
                Title = "رمان",
                Description = "رمان‌های معاصر و کلاسیک",
                Books = new List<Book>
                {
                    new Book
                    {
                        Id = 2,
                        Title = "کلیدر",
                        Isbn = "9789876543210",
                        Stock = 5,
                        Description = "رمان حماسی اثر محمود دولت‌آبادی",
                        BookCategoryId = 2,
                       
                    }
                }
            },
            new BookCategory
            {
                Id = 3,
                Title = "علمی-تخیلی",
                Description = "داستان‌های علمی و تخیلی",
                Books = new List<Book>
                {
                    new Book
                    {
                        Id = 4,
                        Title = "سفر به مرکز زمین",
                        Isbn = "9782233445566",
                        Stock = 3,
                        Description = "رمان علمی-تخیلی اثر ژول ورن",
                        BookCategoryId = 3,
                        
                    }
                }
            }
        };
    }
}
