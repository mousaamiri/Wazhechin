using System.Reflection.Emit;
using Microsoft.Extensions.Options;
using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;
namespace Wazhechin.ViewModelTests.Wrapper;

public class ChangeTrackingSimplePropertyTests:BaseInitTests
{

    [Fact]
    public void Should_Store_Original_Value()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        Assert.Equal("Mousa",wrapper.FirstName);
        Assert.Equal("Mousa",wrapper.FirstNameOriginalValue);

        wrapper.FirstName = "Nazanin";
        Assert.Equal("Mousa",wrapper.FirstNameOriginalValue);
        Assert.Equal("Nazanin",wrapper.FirstName);
    }

    [Fact]
    public void Should_Set_IsChanged()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        Assert.False(wrapper.FirstNameIsChanged);
        Assert.False(wrapper.IsChanged);

        wrapper.FirstName = "Nazanin";
        Assert.True(wrapper.FirstNameIsChanged);
        Assert.True(wrapper.IsChanged);
        
        wrapper.FirstName = "Mousa";
        Assert.False(wrapper.FirstNameIsChanged);
        Assert.False(wrapper.IsChanged);
    }

    [Fact]
    public void Should_Raise_PropertyChanged_For_TitleIsChanged()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        var changed = false;
        wrapper.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(wrapper.FirstNameIsChanged))
            {
                changed = true;
            }
        };
        wrapper.FirstName = "Nazanin";
        Assert.True(changed);
    }

    [Fact]
    public void Should_Raise_PropertyChanged_For_IsChanged()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        var changed = false;
        wrapper.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == nameof(wrapper.IsChanged))
            {
                changed = true;
            }
        };
        wrapper.FirstName = "Nazanin";
        Assert.True(changed);
    }

    [Fact]
    public void Should_Accept_Changes()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        wrapper.FirstName = "Nazanin";
        Assert.Equal("Mousa", wrapper.FirstNameOriginalValue);
        Assert.Equal("Nazanin", wrapper.FirstName);
        Assert.True( wrapper.FirstNameIsChanged);
        Assert.True( wrapper.IsChanged);
        
        wrapper.AcceptChanges();
        Assert.Equal("Nazanin", wrapper.FirstNameOriginalValue);
        Assert.Equal("Nazanin", wrapper.FirstName);
        Assert.False( wrapper.FirstNameIsChanged);
        Assert.False( wrapper.IsChanged);
    }

    [Fact]
    public void Should_RejectChanges()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        wrapper.FirstName = "Nazanin";
        Assert.Equal("Mousa", wrapper.FirstNameOriginalValue);
        Assert.Equal("Nazanin", wrapper.FirstName);
        Assert.True( wrapper.FirstNameIsChanged);
        Assert.True( wrapper.IsChanged);
        
        wrapper.RejectChanges();
        Assert.Equal("Mousa", wrapper.FirstNameOriginalValue);
        Assert.Equal("Mousa", wrapper.FirstName);
        Assert.False(wrapper.FirstNameIsChanged);
        Assert.False(wrapper.IsChanged);
    }
}