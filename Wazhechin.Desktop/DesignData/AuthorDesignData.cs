using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Wazhechin.Model;

namespace Wazhechin.Desktop.DesignData;

public class AuthorDesignData
{
    public ObservableCollection<Author> Entities { get; }

    public AuthorDesignData()
    {
        Entities = new ObservableCollection<Author>
            {
                new Author
                {
                    Id = 1,
                    FirstName = "ناصر",
                    LastName = "خسرو",
                    Pseudonym = "حجت‌الاسلام",
                    
                },
                new Author
                {
                    Id = 2,
                    FirstName = "فروغ",
                    LastName = "فرخزاد",
                    Pseudonym = null,
                    
                },
                new Author
                {
                    Id = 3,
                    FirstName = "احمد",
                    LastName = "شاملو",
                    Pseudonym = "الف. بامداد",
                    
                },
                new Author
                {
                    Id = 4,
                    FirstName = "سهراب",
                    LastName = "سپهری",
                    Pseudonym = null,
                    
                },
                new Author
                {
                    Id = 5,
                    FirstName = "نیما",
                    LastName = "یوشیج",
                    Pseudonym = "پدر شعر نو",
                   
                },
                new Author
                {
                    Id = 6,
                    FirstName = "پروین",
                    LastName = "اعتصامی",
                    Pseudonym = null,
                    
                },
                new Author
                {
                    Id = 7,
                    FirstName = "مهدی",
                    LastName = "اخوان ثالث",
                    Pseudonym = "م. امید",
                    
                }
            };
    }
}

