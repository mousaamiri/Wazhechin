using Wazhechin.Model;
using Wazhechin.ViewModel.Wrapper;
using Xunit;

namespace Wazhechin.ViewModelTests.Wrapper;

public class BasicTests:BaseInitTests
{
  

    [Fact]
    public void Should_Contain_Model_In_ModelWrapper()
    {
        //Arrange 
        var wrapper = new MemberWrapper(MemberTestEntity);

        //Assert
        Assert.NotNull(wrapper.Model);
        Assert.Equal(MemberTestEntity, wrapper.Model);
    }

    [Fact]
    public void Should_Throw_ArgumentNullException_If_Model_Is_Null()
    {
        // Arrange & Act
        var exception = Assert.Throws<ArgumentNullException>(() => new MemberWrapper(null));

        // Assert
        Assert.Equal("model", exception.ParamName);
        Assert.Equal("The model cannot be null. (Parameter 'model')", exception.Message);
        Assert.Contains("The model cannot be null.", exception.Message);
    }

    [Fact]
    public void Should_Throw_ArgumentException_If_ComplexProperty_IsNull()
    {
        // Arrange 
        MemberTestEntity.MemberAddress = null;
        // Act
        var exception = Assert.Throws<ArgumentException>(() => new MemberWrapper(MemberTestEntity));

        // Assert
        Assert.Equal("MemberAddress", exception.ParamName);
    }

    [Fact]
    public void Should_Throw_ArgumentException_If_CollectionProperty_IsNull()
    {
        // Arrange 
        MemberTestEntity.Loans = null;
        // Act
        var exception = Assert.Throws<ArgumentException>(() => new MemberWrapper(MemberTestEntity));

        // Assert
        Assert.Equal("Loans", exception.ParamName);
    }
}