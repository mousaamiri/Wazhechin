using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Wazhechin.Model.Base;

namespace Wazhechin.Model;

[Index(nameof(Mobile), IsUnique = true)]
[Index(nameof(NationalCode), IsUnique = true)]
public class Member : BaseEntity
{
    public Member()
    {
        NationalCode = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        Mobile = string.Empty;
        MemberAddress = null!;
        Loans = [];
    }

    public Member(Member model) : base(model.Id)
    {
        NationalCode = model.NationalCode;
        FirstName = model.FirstName;
        LastName = model.LastName;
        Mobile = model.Mobile;
        MemberAddress = model.MemberAddress;
        Loans = model.Loans;
    }

    [Required(ErrorMessage = "کد ملی نمی‌تواند خالی باشد.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "کد ملی باید 10 رقم باشد.")]
    [MaxLength(10, ErrorMessage = "کد ملی نمی‌تواند بیش از {1} رقم باشد.")]
    [DisplayName("کد ملی")]
    public string NationalCode { get; set; }

    [Required(ErrorMessage = "نام نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "نام باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("نام")]
    public string FirstName { get; set; }

    [Required(ErrorMessage = "نام خانوادگی نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام خانوادگی نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "نام خانوادگی باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("نام خانوادگی")]
    public string LastName { get; set; }

    [Required(ErrorMessage = "شماره موبایل نمی‌تواند خالی باشد.")]
    [Phone(ErrorMessage = "فرمت شماره موبایل معتبر نیست.")]
    [MaxLength(11, ErrorMessage = "شماره موبایل نمی‌تواند بیش از {1} رقم باشد.")]
    [DisplayName("موبایل")]
    public string Mobile { get; set; }
    [DisplayName("نام کامل")]
    public string FullName => $"{FirstName} {LastName}";

    [Required(ErrorMessage = "آدرس عضو نمی‌تواند خالی باشد.")]
    public MemberAddress MemberAddress { get; set; }

    [Required(ErrorMessage = "لیست امانت‌ها نمی‌تواند خالی باشد.")]
    public List<Loan> Loans { get; set; }
    
}
