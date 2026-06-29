using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;
public class ValidationClassLevelTests:BaseInitTests
{

    public ValidationClassLevelTests()
    {
        LoanTestEntity.ReturnDate = null ; 
    }

    [Fact]
    public void Should_Return_ValidationErrors_If_LoansCount_Are_MoreThan_3()
    {
        // Arrange
        var loan1 = new Loan { Book = BookTestEntity, ReturnDate = null };
        var loan2 = new Loan { Book = BookTestEntity, ReturnDate = null };
        var loan3 = new Loan { Book = BookTestEntity, ReturnDate = null };
        var wrapper = new MemberWrapper(MemberTestEntity);
        
        
        // Act
        wrapper.Loans.Add(new LoanWrapper(loan1));
        wrapper.Loans.Add(new LoanWrapper(loan2));
        wrapper.Loans.Add(new LoanWrapper(loan3));

        // Assert
        Assert.False(wrapper.IsValid); 
        var errors = wrapper.GetErrors(nameof(wrapper.Loans)).Cast<string>().ToList();
        Assert.Single(errors);
        Assert.Contains("شما حداکثر میتوانید 3 امانت داشته باشید", errors.First()); 
    }
}