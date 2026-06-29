using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Wazhechin.Model;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.Wrapper;

namespace Wazhechin.ViewModel.ViewModels.Account;

public class AuthenticationViewModel : NotifyDataErrorInfoBase
{
    private readonly IAuthService _authService;
    private readonly IMessageService _msgService;
    private UserWrapper _wrapper;
    public event Action<bool>? OnAuthenticationResult;

    public AuthenticationViewModel(IAuthService authService, IMessageService msgService)
    {
        _authService = authService;
        _msgService = msgService;
        LoginCommand = new AsyncDelegateCommand(LoginExecuteAsync, CanExecute);
        RegisterCommand = new AsyncDelegateCommand(RegisterExecuteAsync, CanExecute);
        OnPropertyChanged("");//My trick to notify all properties to be validated.
    }



    public ICommand LoginCommand { get; }
    public ICommand RegisterCommand { get; }

    private string _username;
    [Required(ErrorMessage = "نام کاربری نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام کاربری نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(5, ErrorMessage = "نام کاربری باید حداقل {1} کاراکتر باشد.")]
    [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "نام کاربری فقط می‌تواند شامل حروف و اعداد باشد.")]
    [DisplayName("نام کاربری")]
    public string Username
    {
        get => _username;
        set
        {
            if (SetProperty(ref _username, value))
            {
                ValidateProperty(value);
                InvalidateCommands();
            }

        }
    }
    private string _password;
    [Required(ErrorMessage = "رمز عبور نمی‌تواند خالی باشد.")]
    [DataType(DataType.Password)]
    [MaxLength(100, ErrorMessage = "رمز عبور نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(5, ErrorMessage = "رمز عبور باید حداقل {1} کاراکتر باشد.")]
    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value))
            {
                ValidateProperty(value);
                InvalidateCommands();
            }
        }
    }

    private string _confirmPassword;
    [Required(ErrorMessage = "تایید رمز عبور نمی‌تواند خالی باشد.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "رمز عبور و تکرار آن مطابقت ندارند.")]
    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (SetProperty(ref _confirmPassword, value))
            {
                ValidateProperty(value);
                InvalidateCommands();
            }
        }
    }

    private string _email;
    [Required(ErrorMessage = "ایمیل نمی‌تواند خالی باشد.")]
    [DataType(DataType.EmailAddress)]
    [MinLength(3, ErrorMessage = "نام کاربری باید حداقل {1} کاراکتر باشد.")]
    [MaxLength(100, ErrorMessage = "ایمیل نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل نامعتبر است.")]
    [DisplayName("ایمیل")]
    public string Email
    {
        get => _email;
        set
        {
            if (SetProperty(ref _email, value))
            {
                ValidateProperty(value);
                InvalidateCommands();
            }
        }
    }

    private bool _isAuthenticating;

    public bool IsAuthenticating
    {
        get => _isAuthenticating;
        set => SetProperty(ref _isAuthenticating, value);
    }

    private bool _isRegisterMode;

    public bool IsRegisterMode
    {
        get => _isRegisterMode;
        set => SetProperty(ref _isRegisterMode, value);
    }

    private bool CanExecute()
    {
        var requiredProperties = IsRegisterMode
            ? new[] { nameof(Username), nameof(Password), nameof(ConfirmPassword), nameof(Email) }
            : new[] { nameof(Username), nameof(Password) };

        return !requiredProperties.Any(prop => GetErrors(prop).Cast<string>().Any()) &&
               !string.IsNullOrEmpty(Username?.Trim()) &&
               !string.IsNullOrEmpty(Password?.Trim()) &&
               (!IsRegisterMode || (!string.IsNullOrEmpty(ConfirmPassword?.Trim()) && !string.IsNullOrEmpty(Email?.Trim()))) &&
               !IsAuthenticating;
    }
    private async Task RegisterExecuteAsync()
    {
        IsAuthenticating = true;
        try
        {
            var result = await _authService.RegisterAsync(Username, Password, Email);
            if (result.IsSuccess)
            {
                _msgService.ShowSuccess("با موفقیت ثبت نام شدید.", "ثبت نام");
                OnAuthenticationResult?.Invoke(true);
            }
            else
            {
                _msgService.ShowError(result.Message,"خطای ثبت نام");
                OnAuthenticationResult?.Invoke(false);
            }
        }
        finally
        {
            IsAuthenticating = false;
            Username = string.Empty;
            Password = string.Empty;
            ConfirmPassword = string.Empty;
            Email = string.Empty;
        }
    }

    private async Task LoginExecuteAsync()
    {
        IsAuthenticating = true;
        try
        {
            var result = await _authService.LoginAsync(Username, Password);
            if (result.IsSuccess)
            {
                _msgService.ShowSuccess("با موفقیت وارد شدید.", "ورود");
                OnAuthenticationResult?.Invoke(true);

            }
            else
            {
                _msgService.ShowError(result.Message,"خطای ورود");
                OnAuthenticationResult?.Invoke(false);
            }
        }
        finally
        {
            IsAuthenticating = false;
            Username = string.Empty;
            Password = string.Empty;
        }
    }
    private void ValidateProperty<T>(T value, [CallerMemberName] string? propertyName = null)
    {
        ClearErrors(propertyName);
        if (propertyName == nameof(ConfirmPassword) && !IsRegisterMode ||
            propertyName == nameof(Email) && !IsRegisterMode)
        {
            return;
        }
        var results = new List<ValidationResult>();
        var context = new ValidationContext(this) { MemberName = propertyName };
        var isValid = Validator.TryValidateProperty(value, context, results);
        if (!isValid)
        {
            foreach (var result in results.ToList())
            {
                if (result.ErrorMessage != null && propertyName != null)
                    AddError(propertyName, result.ErrorMessage);
            }
        }
    }
    private void InvalidateCommands()
    {
        ((AsyncDelegateCommand)LoginCommand).RaiseCanExecuteChanged();
        ((AsyncDelegateCommand)RegisterCommand).RaiseCanExecuteChanged();
    }
}