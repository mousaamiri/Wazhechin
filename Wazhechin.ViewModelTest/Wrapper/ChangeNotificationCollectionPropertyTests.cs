using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;

public class ChangeNotificationCollectionPropertyTests:BaseInitTests
{

    [Fact]
    public void Should_Initialize_AuthorsProperty()
    {
        // Arrange
        var wrapper = new MemberWrapper(MemberTestEntity);
        // Assert
        Assert.NotNull(wrapper.Loans);
        CheckIfModelAuthorsCollectionIsInSync(wrapper);
    }

    [Fact]
    public void Should_BeInSync_After_Adding_Author()
    {
        // Arrange
        MemberTestEntity.Loans.Remove(LoanTestEntity);
        var wrapper = new MemberWrapper(MemberTestEntity);
        // Act
        wrapper.Loans.Add(new LoanWrapper(LoanTestEntity));
        // Assert
        CheckIfModelAuthorsCollectionIsInSync(wrapper);
    }

    [Fact]
    public void Should_BeInSync_After_Removing_Author()
    {
        // Arrange
        var wrapper = new MemberWrapper(MemberTestEntity);
        var loanToRemove = wrapper.Loans.Single(x => x.Model == LoanTestEntity);
        // Act
        wrapper.Loans.Remove(loanToRemove);
        // Assert
        CheckIfModelAuthorsCollectionIsInSync(wrapper);
    }

    [Fact]
    public void Should_BeInSync_After_ClearingAuthors()
    {
        // Arrange
        var wrapper = new MemberWrapper(MemberTestEntity);
        // Act
        wrapper.Loans.Clear();
        // Assert
        CheckIfModelAuthorsCollectionIsInSync(wrapper);
    }

    private void CheckIfModelAuthorsCollectionIsInSync(MemberWrapper wrapper)
    {
        Assert.Equal(MemberTestEntity.Loans, wrapper.Loans.Select(x => x.Model));
        Assert.Equal(MemberTestEntity.Loans.Count, wrapper.Loans.Count);
        Assert.True(MemberTestEntity.Loans.All(x => wrapper.Loans.Any(w => w.Model == x)));
    }
}