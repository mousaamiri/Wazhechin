using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;

public class ChangeNotificationComplexPropertyTests:BaseInitTests
{
    [Fact]
    public void Should_Initialize_BookCategoryProperty()
    {
        // Arrange
        var wrapper = new MemberWrapper(MemberTestEntity);
        // Assert
        Assert.NotNull(wrapper.MemberAddress);
        Assert.Equal(MemberTestEntity.MemberAddress, wrapper.MemberAddress.Model);
    }

    
}