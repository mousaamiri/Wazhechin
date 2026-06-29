using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model.Base;

namespace Wazhechin.Model;

[Index(nameof(UserName), IsUnique = true)]
[Index(nameof(Email), IsUnique = true)]
public class User : BaseEntity
{
	public User()
	{
		UserName = string.Empty;
		Password = string.Empty;
		PasswordSalt = string.Empty;
		Role = string.Empty;
		Email = string.Empty;
		IsActive = true;
	}

	public User(User model, string password, string salt) : base(model.Id)
	{
		UserName = model.UserName;
		Password = password;
		PasswordSalt = salt;
		Role = model.Role;
		Email = model.Email;
		IsActive = model.IsActive;
	}

	[Required(ErrorMessage = "نام کاربری نمی‌تواند خالی باشد.")]
	[MaxLength(50, ErrorMessage = "نام کاربری نمی‌تواند بیش از {1} کاراکتر باشد.")]
	[MinLength(5, ErrorMessage = "نام کاربری باید حداقل {1} کاراکتر باشد.")]
	[RegularExpression(@"^[a-zA-Z0-9]+$", ErrorMessage = "نام کاربری فقط می‌تواند شامل حروف و اعداد باشد.")]
    [DisplayName("نام کاربری")]
    public string UserName { get; set; }

	[Required(ErrorMessage = "رمز عبور نمی‌تواند خالی باشد.")]
	[MaxLength(256, ErrorMessage = "رمز عبور هش شده نمی‌تواند بیش از {1} کاراکتر باشد.")]
	public string Password { get; set; }

	[Required(ErrorMessage = "Salt رمز عبور نمی‌تواند خالی باشد.")]
	[MaxLength(256, ErrorMessage = "Salt رمز عبور نمی‌تواند بیش از {1} کاراکتر باشد.")]
	public string PasswordSalt { get; set; }

	[Required(ErrorMessage = "نقش نمی‌تواند خالی باشد.")]
	[MaxLength(50, ErrorMessage = "نقش نمی‌تواند بیش از {1} کاراکتر باشد.")]
	[MinLength(3, ErrorMessage = "نقش باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("نقش")]
	public string Role { get; set; }

	[Required(ErrorMessage = "ایمیل نمی‌تواند خالی باشد.")]
	[MaxLength(100, ErrorMessage = "ایمیل نمی‌تواند بیش از {1} کاراکتر باشد.")]
	[EmailAddress(ErrorMessage = "فرمت ایمیل نامعتبر است.")]
    [DisplayName("ایمیل")]
	public string Email { get; set; }

	public bool IsActive { get; set; }
}