using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;

namespace Wazhechin.Desktop.DesignData;


public class SingleMemberDesignData
{
    public SingleMemberDesignData()
    {
        var book1 = new Book
        {
            Id = 101,
            Title = "ملت عشق",
            Isbn = "1234567890",
            Stock = 5,
           // BookCategory = new BookCategory { Id = 1, Title = "رمان" }
        };

        var book2 = new Book
        {
            Id = 102,
            Title = "شازده کوچولو",
            Isbn = "0987654321",
            Stock = 2,
           // BookCategory = new BookCategory { Id = 2, Title = "ادبیات" }
        };

        var member = new Member
        {
            Id = 1,
            NationalCode = "1234567890",
            FirstName = "علی",
            LastName = "محمدی",
            Mobile = "09123456789",
            MemberAddress = new MemberAddress
            {
                City = "تهران",
                Address = "خیابان ولیعصر، کوچه اول",
                PostalCode = "1234567890"
            },
            Loans = new List<Loan>
            {
                new Loan
                {
                    BookId = book1.Id,
                    Book = book1,
                    LoanDate = DateTime.Now.AddDays(-10),
                    MemberId = 1
                },
                new Loan
                {
                    BookId = book2.Id,
                    Book = book2,
                    LoanDate = DateTime.Now.AddDays(-20),
                    ReturnDate = DateTime.Now.AddDays(-5),
                    MemberId = 1
                }
            }
        };

        foreach (var loan in member.Loans)
        {
            loan.Member = member;
        }

        Wrapper = new MemberWrapper(member);
    }

    public MemberWrapper Wrapper { get; }
}

