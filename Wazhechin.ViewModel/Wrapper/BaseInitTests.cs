using Wazhechin.Model;

namespace Wazhechin.ViewModel.Wrapper;

public class BaseInitTests
{
    protected readonly Member MemberTestEntity;
    protected readonly Loan LoanTestEntity;
    protected readonly Book BookTestEntity;

    protected BaseInitTests()
    {
        BookTestEntity = new Book
        {
            Title = "Divan Hafez",
        };
         LoanTestEntity = new Loan { Book = BookTestEntity };
        MemberTestEntity = new Member
        {
            FirstName = "Mousa",
            LastName = "Amiri",
            Mobile = "09121112233",
            NationalCode = "6000112233",
            MemberAddress = new MemberAddress(){City = "Tehran",Address = "Tehran-Azadi",PostalCode = "0123456789"},
            Loans = [LoanTestEntity,new Loan()]
        };
    
    }
}