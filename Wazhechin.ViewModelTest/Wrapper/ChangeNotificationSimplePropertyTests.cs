using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;

public class ChangeNotificationSimplePropertyTests:BaseInitTests
{
    [Fact]
    public void Should_RaisePropertyChanged_When_PropertyChanged()
    {
        // Arrange
        var wrapper = new MemberWrapper(MemberTestEntity);
        bool propertyChanged = false;
        wrapper.PropertyChanged += (sender, e) =>
        {
            if(e.PropertyName==nameof(wrapper.FirstName))
                propertyChanged = true;
        };
        // Act
        wrapper.FirstName = "New Firstname";
        // Assert
        Assert.True(propertyChanged);
    }

    [Fact]
    public void Should_Not_RaisePropertyChanged_When_Same_Value_Set()
    {
        // Arrange
        var wrapper = new MemberWrapper(MemberTestEntity);
        bool propertyChanged = false;
        wrapper.PropertyChanged += (sender, e) =>
        {
            if(e.PropertyName == nameof(wrapper.FirstName))
                propertyChanged = true;
        };
        wrapper.FirstName = "Mousa";
        Assert.False(propertyChanged);
    }
}