using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;

public class ValidationComplexPropertyTests:BaseInitTests
{

    [Fact]
    public void Should_Set_IsValid_Of_Root()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        Assert.True(wrapper.IsValid);

        wrapper.MemberAddress.City = "";
        Assert.False(wrapper.IsValid);
        
        wrapper.MemberAddress.City = "Fiction";
        Assert.True(wrapper.IsValid);
    }

    [Fact]
    public void Should_Set_IsValid_Of_Root_After_Initialization()
    {
        MemberTestEntity.MemberAddress.City = "";
        var wrapper = new MemberWrapper(MemberTestEntity);
        Assert.False(wrapper.IsValid);
        
        wrapper.MemberAddress.City = "Fiction";
        Assert.True(wrapper.IsValid);
    }

    [Fact]
    public void Should_Raise_PropertyChangedEvent_For_IsValid_Of_Root()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        var fired = false;
        wrapper.PropertyChanged += (sender, args) =>
        {
            if(args.PropertyName==nameof(wrapper.IsValid))
                fired = true;
        };
        wrapper.MemberAddress.City = "";
        Assert.True(fired);

        fired = false;
        wrapper.MemberAddress.City = "Al Chemist";
        Assert.True(fired);
    }
}