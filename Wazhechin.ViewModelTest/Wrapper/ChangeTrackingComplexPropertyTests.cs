using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;

public class ChangeTrackingComplexPropertyTests:BaseInitTests
{

    [Fact]
    public void Should_SetIsChanged_For_Root()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        Assert.False(wrapper.IsChanged);

        wrapper.MemberAddress.City="Dubai";
        Assert.True(wrapper.IsChanged);

        wrapper.MemberAddress.City = "Tehran";
        Assert.False(wrapper.IsChanged);
    }

    [Fact]
    public void Should_RaisePropertyChanged_For_ComplexProperty()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        var propertyChangedFired = false;
        wrapper.PropertyChanged += (sender, e) =>
        {
            if (e.PropertyName == nameof(wrapper.IsChanged))
                propertyChangedFired = true;
        };

        wrapper.MemberAddress.City = "Dubai";
        Assert.True(propertyChangedFired);
    }

    [Fact]
    public void Should_AcceptChanges_For_Root()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        wrapper.MemberAddress.City = "Dubai";
        Assert.True(wrapper.IsChanged);
        Assert.True(wrapper.MemberAddress.CityIsChanged);
        Assert.Equal("Dubai", wrapper.MemberAddress.City);
        Assert.Equal("Tehran", wrapper.MemberAddress.CityOriginalValue);
        
        wrapper.AcceptChanges();
        Assert.False(wrapper.IsChanged);
        Assert.False(wrapper.MemberAddress.CityIsChanged);
        Assert.Equal("Dubai", wrapper.MemberAddress.City);
        Assert.Equal("Dubai",wrapper.MemberAddress.CityOriginalValue);
    }

    [Fact]
    public void Should_RejectChanges_For_Root()
    {
        var wrapper = new MemberWrapper(MemberTestEntity);
        wrapper.MemberAddress.City = "Dubai";
        Assert.True(wrapper.IsChanged);
        Assert.True(wrapper.MemberAddress.CityIsChanged);
        Assert.Equal("Dubai", wrapper.MemberAddress.City);
        Assert.Equal("Tehran", wrapper.MemberAddress.CityOriginalValue);
        
        wrapper.RejectChanges();
        Assert.False(wrapper.IsChanged);
        Assert.False(wrapper.MemberAddress.CityIsChanged);
        Assert.Equal("Tehran", wrapper.MemberAddress.City);
        Assert.Equal("Tehran", wrapper.MemberAddress.CityOriginalValue);
    }
}