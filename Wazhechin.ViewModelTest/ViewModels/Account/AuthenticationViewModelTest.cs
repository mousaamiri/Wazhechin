using System.ComponentModel;
using FluentAssertions;
using Moq;
using Wazhechin.Common;
using Wazhechin.Model;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.Wrapper;
using Xunit;
using Wazhechin.ViewModelTests.Extensions;

namespace Wazhechin.ViewModelTests.ViewModels.Account;

public class AuthenticationViewModelTest
{
    private readonly ViewModel.ViewModels.Account.AuthenticationViewModel _vm;
    private readonly Mock<IAuthService> _serviceMoq;
    private readonly Mock<IMessageService> _msgService;


    public AuthenticationViewModelTest()
    {
        _serviceMoq = new Mock<IAuthService>();
        _msgService = new Mock<IMessageService>();
        _vm = new ViewModel.ViewModels.Account.AuthenticationViewModel(_serviceMoq.Object, _msgService.Object);
    }

    #region Test

    #region Validation and Notification Can Execute For Commands

    [Theory]
    [InlineData("Username")]
    [InlineData("Password")]
    [InlineData("ConfirmPassword")]
    [InlineData("Email")]
    public void Should_RaisePropertyChangedEvent_When_PropertiesChanged(string propertyName)
    {
        //Arrange //Act
        var property = _vm.GetType().GetProperty(propertyName);
        var fired = _vm.IsPropertyChangedFired(
            () => { property?.SetValue(_vm, "Changed"); }, propertyName);
        //Assert
        fired.Should().BeTrue();
    }

    [Theory]
    [InlineData("IsRegisterMode")]
    [InlineData("IsAuthenticating")]
    public void Should_RaisePropertyChangedEvent_When_BoolPropertiesChanged(string propertyName)
    {
        //Arrange //Act
        var property = _vm.GetType().GetProperty(propertyName);
        var fired = _vm.IsPropertyChangedFired(
            () => { property?.SetValue(_vm, true); }, propertyName);
        //Assert
        fired.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "", false)]
    [InlineData("  ", "  ", false)]
    [InlineData(null, null, false)]
    [InlineData("username", "", false)]
    [InlineData("", "password", false)]
    [InlineData("username", "password", true)]
    public void LoginCommand_CanExecute_ReturnsExpectedResult(string username, string password, bool expectedResult)
    {
        // Arrange
        _vm.IsRegisterMode = false;
        _vm.IsAuthenticating = false;
        _vm.Username = username;
        _vm.Password = password;

        // Act
        var canExecute = _vm.LoginCommand.CanExecute(null);

        // Assert
        canExecute.Should().Be(expectedResult);
    }

    [Theory]
    [InlineData("", "", "", "", false)]
    [InlineData("username", "password", "password", "test@email.com", true)]
    [InlineData("username", "password", "wrong", "test@email.com", false)]
    [InlineData("username", "password", "password", "", false)]
    [InlineData("username", "password", "", "test@email.com", false)]
    [InlineData("  ", "  ", "  ", "  ", false)]
    [InlineData(null, null, null, null, false)]
    public void RegisterCommand_CanExecute_ReturnsExpectedResult(string username, string password,
        string confirmPassword, string email, bool expectedResult)
    {
        // Arrange
        _vm.IsRegisterMode = true;
        _vm.IsAuthenticating = false;
        _vm.Username = username;
        _vm.Password = password;
        _vm.ConfirmPassword = confirmPassword;
        _vm.Email = email;

        // Act
        var canExecute = _vm.RegisterCommand.CanExecute(null);

        // Assert
        canExecute.Should().Be(expectedResult);
    }

    [Fact]
    public void CanExecute_WhenAuthenticating_ReturnsFalse()
    {
        // Arrange
        _vm.IsRegisterMode = false;
        _vm.IsAuthenticating = true;
        _vm.Username = "username";
        _vm.Password = "password";

        // Act
        var canExecuteLogin = _vm.LoginCommand.CanExecute(null);

        // Arrange (Register mode)
        _vm.IsRegisterMode = true;
        _vm.ConfirmPassword = "password";
        _vm.Email = "test@email.com";

        // Act
        var canExecuteRegister = _vm.RegisterCommand.CanExecute(null);

        // Assert
        canExecuteLogin.Should().BeFalse();
        canExecuteRegister.Should().BeFalse();
    }

    [Fact]
    public void LoginCommand_ValidatesInputsCorrectly()
    {
        // Arrange
        _vm.IsRegisterMode = false;
        _vm.IsAuthenticating = false;
        _vm.Username = "ab"; // Less than 3 characters
        _vm.Password = "12345"; // Less than 6 characters

        // Act
        var canExecute = _vm.LoginCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeFalse();
    }

    [Fact]
    public void RegisterCommand_ValidatesInputsCorrectly()
    {
        // Arrange
        _vm.IsRegisterMode = true;
        _vm.IsAuthenticating = false;
        _vm.Username = "username";
        _vm.Password = "password";
        _vm.ConfirmPassword = "password";
        _vm.Email = "invalid"; // Invalid email format

        // Act
        var canExecute = _vm.RegisterCommand.CanExecute(null);

        // Assert
        canExecute.Should().BeFalse();
    }

    [Theory]
    [InlineData("Username", "test")]
    [InlineData("Password", "pass")]
    [InlineData("ConfirmPassword", "conf pass")]
    [InlineData("Email", "test@mail.com")]
    public void Should_Raise_CanExecuteChanged_When_Username_Changes(string propertyName, string propertyValue)
    {
        // Arrange
        var loginChangedRaised = false;
        var registerChangedRaised = false;

        _vm.LoginCommand.CanExecuteChanged += (s, e) => loginChangedRaised = true;
        _vm.RegisterCommand.CanExecuteChanged += (s, e) => registerChangedRaised = true;

        // Act
        var property = _vm.GetType().GetProperty(propertyName);
        property?.SetValue(_vm, propertyValue);

        // Assert
        loginChangedRaised.Should().BeTrue();
        registerChangedRaised.Should().BeTrue();
    }

    #endregion

    [Fact]
    public void LoginCommand_SuccessfulLogin_CallsServiceAndTriggersEvent()
    {
        // Arrange
        var eventTriggered = false;
        _vm.OnAuthenticationResult += result => eventTriggered = result;
        _vm.IsRegisterMode = false;
        _vm.IsAuthenticating = false;
        _vm.Username = "user";
        _vm.Password = "password";
        _serviceMoq.Setup(s => s.LoginAsync(_vm.Username, _vm.Password))
            .ReturnsAsync(Result<bool>.Success(true, "با موفقیت وارد شدید."));

        // Act
        _vm.LoginCommand.Execute(null);

        // Assert
        _serviceMoq.Verify(s => s.LoginAsync("user", "password"), Times.Once());
        _msgService.Verify(m => m.ShowSuccess("با موفقیت وارد شدید.", "ورود"), Times.Once());
        eventTriggered.Should().BeTrue();
        _vm.IsAuthenticating.Should().BeFalse();
        _vm.Username.Should().BeEmpty();
        _vm.Password.Should().BeEmpty();
    }

    [Fact]
    public void LoginCommand_FailedLogin_TriggersEventWithFalse()
    {
        // Arrange
        bool eventTriggered = false;
        _vm.OnAuthenticationResult += result => eventTriggered = result;
        _vm.IsRegisterMode = false;
        _vm.IsAuthenticating = false;
        _vm.Username = "user";
        _vm.Password = "wrong";
        _serviceMoq.Setup(s => s.LoginAsync("user", "wrong"))
            .ReturnsAsync(Result<bool>.Failure("نام کاربری یا رمز عبور اشتباه است."));

        // Act
        _vm.LoginCommand.Execute(null);

        // Assert
        _serviceMoq.Verify(s => s.LoginAsync("user", "wrong"), Times.Once());
        _msgService.Verify(m => m.ShowError("نام کاربری یا رمز عبور اشتباه است.", "خطای ورود"), Times.Once());
        eventTriggered.Should().BeFalse();
        _vm.IsAuthenticating.Should().BeFalse();
        _vm.Username.Should().BeEmpty();
        _vm.Password.Should().BeEmpty();
    }

    [Fact]
    public void RegisterCommand_SuccessfulRegistration_CallsServiceAndTriggersEvent()
    {
        // Arrange
        bool eventTriggered = false;
        _vm.OnAuthenticationResult += result => eventTriggered = result;
        _vm.IsRegisterMode = true;
        _vm.IsAuthenticating = false;
        _vm.Username = "user";
        _vm.Password = "password";
        _vm.ConfirmPassword = "password";
        _vm.Email = "mail@test.com";
        _serviceMoq.Setup(s => s.RegisterAsync("user", "password", "mail@test.com"))
            .ReturnsAsync(Result<bool>.Success(true, "با موفقیت ثبت نام شدید."));

        // Act
        _vm.RegisterCommand.Execute(null);

        // Assert
        _serviceMoq.Verify(s => s.RegisterAsync("user", "password", "mail@test.com"), Times.Once());
        _msgService.Verify(m => m.ShowSuccess("با موفقیت ثبت نام شدید.", "ثبت نام"), Times.Once());
        eventTriggered.Should().BeTrue();
        _vm.IsAuthenticating.Should().BeFalse();
        _vm.Username.Should().BeEmpty();
        _vm.Password.Should().BeEmpty();
        _vm.ConfirmPassword.Should().BeEmpty();
        _vm.Email.Should().BeEmpty();
    }

    [Fact]
    public void RegisterCommand_FailedRegistration_TriggersEventWithFalse()
    {
        // Arrange
        bool eventTriggered = false;
        _vm.OnAuthenticationResult += result => eventTriggered = result;
        _vm.IsRegisterMode = true;
        _vm.IsAuthenticating = false;
        _vm.Username = "user";
        _vm.Password = "password";
        _vm.ConfirmPassword = "password";
        _vm.Email = "mail@test.com";
        _serviceMoq.Setup(s => s.RegisterAsync("user", "password", "mail@test.com"))
            .ReturnsAsync(Result<bool>.Failure("نام کاربری قبلاً ثبت شده است."));

        // Act
        _vm.RegisterCommand.Execute(null);

        // Assert
        _serviceMoq.Verify(s => s.RegisterAsync("user", "password", "mail@test.com"), Times.Once());
        _msgService.Verify(m => m.ShowError("نام کاربری قبلاً ثبت شده است.", "خطای ثبت نام"), Times.Once());
        eventTriggered.Should().BeFalse();
        _vm.IsAuthenticating.Should().BeFalse();
        _vm.Username.Should().BeEmpty();
        _vm.Password.Should().BeEmpty();
        _vm.ConfirmPassword.Should().BeEmpty();
        _vm.Email.Should().BeEmpty();
    }
    [Fact]
    public void LoginCommand_EmptyConfirmPasswordAndEmail_NoValidationErrors()
    {
        // Arrange
        _vm.IsRegisterMode = false;
        _vm.IsAuthenticating = false;
        _vm.Username = "user123";
        _vm.Password = "password123";
        _vm.ConfirmPassword = null; 
        _vm.Email = null;
        _serviceMoq.Setup(s => s.LoginAsync("user123", "password123"))
            .ReturnsAsync(Result<bool>.Success(true, "با موفقیت وارد شدید."));

        // Assert
        _vm.HasErrors.Should().BeFalse();

        // Act
        var canExecute = _vm.LoginCommand.CanExecute(null);
         _vm.LoginCommand.Execute(null);

        //Assert
        canExecute.Should().BeTrue();
        _serviceMoq.Verify(s => s.LoginAsync("user123", "password123"), Times.Once());
        _msgService.Verify(m => m.ShowSuccess("با موفقیت وارد شدید.", "ورود"), Times.Once());
    }
    #endregion
}