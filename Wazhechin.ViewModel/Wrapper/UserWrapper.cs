using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model;

namespace Wazhechin.ViewModel.Wrapper;

public class UserWrapper : ModelWrapper<User>
{
    public UserWrapper(User model) : base(model)
    {
    }

    public int Id
    {
        get => GetValue<int>();
        set => SetValue(value);
    }

    public bool IdIsChanged => GetIsChanged(nameof(Id));
    public int IdOriginalValue => GetOriginalValue<int>(nameof(Id));

    [Required(ErrorMessage = "نام کاربری نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام کاربری نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(5, ErrorMessage = "نام کاربری باید حداقل {1} کاراکتر باشد.")]
    [RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "نام کاربری فقط می‌تواند شامل حروف و اعداد باشد.")]
    [DisplayName("نام کاربری")]
    public string UserName
    {
        get => GetValue<string>();
        set => SetValue(value);
    }

    public bool UserNameIsChanged => GetIsChanged(nameof(UserName));
    public string UserNameOriginalValue => GetOriginalValue<string>(nameof(UserName));

    [Required(ErrorMessage = "ایمیل نمی‌تواند خالی باشد.")]
    [MaxLength(100, ErrorMessage = "ایمیل نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [EmailAddress(ErrorMessage = "فرمت ایمیل نامعتبر است.")]
    [DisplayName("ایمیل")]
    public string Email
    {
        get => GetValue<string>();
        set => SetValue(value);
    }

    public bool EmailIsChanged => GetIsChanged(nameof(Email));
    public string EmailOriginalValue => GetOriginalValue<string>(nameof(Email));

    [Required(ErrorMessage = "رمز عبور نمی‌تواند خالی باشد.")]
    [MaxLength(256, ErrorMessage = "رمز عبور هش شده نمی‌تواند بیش از {1} کاراکتر باشد.")]
    public string Password
    {
        get => GetValue<string>();
        set => SetValue(value);
    }

    public bool PasswordIsChanged => GetIsChanged(nameof(Password));
    public string PasswordOriginalValue => GetOriginalValue<string>(nameof(Password));

    [Required(ErrorMessage = "تایید رمز عبور نمی‌تواند خالی باشد.")]
    [MaxLength(256, ErrorMessage = " تایید رمز عبور نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [Compare(nameof(Password), ErrorMessage = "رمز عبور و تایی رمز عبور باید یکسان باشند.")]
    [DisplayName("تایید رمز عبور")]
    public string ConfirmPassword
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public bool ConfirmPasswordIsChanged => GetIsChanged(nameof(ConfirmPassword));
    public string ConfirmPasswordOriginalValue => GetOriginalValue<string>(nameof(ConfirmPassword));
    public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if(Password!= ConfirmPassword)
        {
            yield return new ValidationResult("رمز عبور و تایید رمز عبور باید یکسان باشند.", new[] { nameof(ConfirmPassword) });
        }
    }
}