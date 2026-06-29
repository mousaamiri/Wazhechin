using System.Globalization;
using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;

public class ChangeTrackingCollectionProperty:BaseInitTests
{

    [Fact]
    public void Should_Set_IsChanged_Of_Root()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        var loanToModify = wrapper.Loans.First();
        var loanToRemove = wrapper.Loans.Last();
        var loanToAdd = new LoanWrapper(new Loan { Book = new Book {Title = "New"}});
        Assert.False(wrapper.IsChanged);
        
        wrapper.Loans.Add(loanToAdd);
        Assert.True(wrapper.IsChanged);
        wrapper.AcceptChanges();
        Assert.False(wrapper.IsChanged);

        wrapper.Loans.Remove(loanToRemove);
        Assert.True(wrapper.IsChanged);
        wrapper.AcceptChanges();
        Assert.False(wrapper.IsChanged);
        
        loanToModify.ReturnDate=new DateTime(1400,4,28,new PersianCalendar());
        Assert.True(wrapper.IsChanged);
    }

    [Fact]
    public void Should_Raise_PropertyChanged_Event_For_IsChangedProperty_Of_Root()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        var changed = false;
        wrapper.PropertyChanged += (sender, e) =>
        {
            if (e.PropertyName == "IsChanged")
            {
                changed = true;
            }
        };
        
        wrapper.Loans.Add(new LoanWrapper(new Loan(){ Book = new Book(){Title = "New"}}));
        Assert.True(changed);

        changed = false;
        wrapper.Loans.Remove(wrapper.Loans.Last());
        Assert.True(changed);
        
        changed=false;
        var loanToModify = wrapper.Loans.First();
        loanToModify.Book.Title = "Modified";
        Assert.True(changed);
    }

    [Fact]
    public void Should_Accept_Changes()
    {
        //Arrange
        var wrapper = new MemberWrapper(MemberTestEntity);
        var loanToModify = wrapper.Loans.First();
        var loanToRemove = wrapper.Loans.Last();
        var loanToAdd = new LoanWrapper(new Loan { Book = new Book {Title = "New"}});
        
        Assert.False(wrapper.IsChanged);
        Assert.Equal(2, wrapper.Loans.Count);
        
        wrapper.Loans.Add(loanToAdd);
        wrapper.Loans.Remove(loanToRemove);
        loanToModify.Book.Title = "Modified";
        
        wrapper.AcceptChanges();
        Assert.False(wrapper.IsChanged);
        Assert.Equal(2, wrapper.Loans.Count);
        Assert.Equal("Modified", loanToModify.Book.Title);
        //Assert.Equal("Modified", loanToModify.Book.TitleOriginalValue);
        //Assert.False(loanToModify.Book.TitleIsChanged);
        Assert.Contains(loanToAdd, wrapper.Loans);
        Assert.DoesNotContain(loanToRemove, wrapper.Loans);
    }

    [Fact]
    public void Should_Reject_Changes()
    {
        //Arrange
        var wrapper = new MemberWrapper(MemberTestEntity);
        var loanToModify = wrapper.Loans.First();
        var loanToRemove = wrapper.Loans.Last();
        var loanToAdd = new LoanWrapper(new Loan() { Book = new Book(){Title = "New"}});
        
        Assert.False(wrapper.IsChanged);
        Assert.Equal(2, wrapper.Loans.Count);
        
        wrapper.Loans.Add(loanToAdd);
        wrapper.Loans.Remove(loanToRemove);
        loanToModify.Book.Title = "Modified";
        
        wrapper.RejectChanges();
        Assert.False(wrapper.IsChanged);
        Assert.Equal(2, wrapper.Loans.Count);
        Assert.Equal("Entity 1", loanToModify.Book.Title);
        //Assert.Equal("Entity 1", loanToModify.Book.TitleOriginalValue);
        //Assert.False(loanToModify.Book.TitleIsChanged);
        
    }
}