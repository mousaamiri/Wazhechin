using System.ComponentModel.DataAnnotations;
using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;

public class ValidationSimpleProperty:BaseInitTests
{
    
    [Fact]
    public void Should_Return_ValidationErrors_If_FirstName_Is_Empty()
    {
        //Arrange
        var wrapper = new MemberWrapper(MemberTestEntity);
        //Act
        wrapper.FirstName = string.Empty;
        //Assert
        var errors=wrapper.GetErrors(nameof(wrapper.FirstName)).Cast<string>().ToList();
        Assert.False(wrapper.IsValid);
        Assert.Single(errors);
        
        var prop = typeof(Member).GetProperty(nameof(Member.FirstName));
        var attribute = prop?.GetCustomAttributes(typeof(RequiredAttribute), true).FirstOrDefault();

        Assert.NotNull(attribute);
        Assert.IsType<RequiredAttribute>(attribute);
    }

    [Fact]
    public void Should_Raise_ErrorChangedEvent_If_FirstName_Set_To_Empty()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        var fired = false;
        wrapper.ErrorsChanged += (sender, e) =>
        {
            if(e.PropertyName==nameof(wrapper.FirstName))
                fired = true;
        };
        
        wrapper.FirstName = string.Empty;
        Assert.True(fired);

        fired = false;
        wrapper.FirstName = "Nazanin";
        Assert.True(fired);
    }

    [Fact]
    public void Should_Set_IsValid()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        Assert.True(wrapper.IsValid);
        
        wrapper.FirstName = "";
        Assert.False(wrapper.IsValid);
        
        wrapper.FirstName = "New FirstName";
        Assert.True(wrapper.IsValid);
    }

    [Fact]
    public void Should_Raise_PropertyChangedEvent_For_IsValid()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        var fired = false;
        wrapper.PropertyChanged += (sender, e) =>
        {
            if(e.PropertyName==nameof(wrapper.IsValid))
                fired = true;
        };
        
        wrapper.FirstName = "";
        Assert.True(fired);
        
        fired = false;
        wrapper.FirstName = "New FirstName";
        Assert.True(fired);
    }

    [Fact]
    public void Should_SetErrors_And_IsValid_After_Initialization()
    {
        MemberTestEntity.FirstName = "";
        var wrapper = new MemberWrapper(MemberTestEntity);
        var errors = wrapper.GetErrors(nameof(wrapper.FirstName)).Cast<string>().ToList();
        Assert.False(wrapper.IsValid);
        Assert.Single(errors);
        
        var prop = typeof(Member).GetProperty(nameof(Member.FirstName));
        var attribute = prop?.GetCustomAttributes(typeof(RequiredAttribute), true).FirstOrDefault();

        Assert.NotNull(attribute);
        Assert.IsType<RequiredAttribute>(attribute);
    }

    [Fact]
    public void Should_Refresh_Errors_And_IsValid_When_RejetChanges()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        Assert.True(wrapper.IsValid);
        Assert.False(wrapper.HasErrors);
        
        wrapper.FirstName = "";
        Assert.True(wrapper.HasErrors);
        Assert.Single(wrapper.GetErrors(nameof(wrapper.FirstName)).Cast<string>().ToList());
        Assert.False(wrapper.IsValid);
        
        wrapper.RejectChanges();
        Assert.True(wrapper.IsValid);
        Assert.False(wrapper.HasErrors);
    }
}