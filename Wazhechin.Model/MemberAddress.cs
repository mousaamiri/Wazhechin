using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model.Base;

namespace Wazhechin.Model;

public class MemberAddress : BaseEntity
{
    public MemberAddress()
    {
        City = string.Empty;
        Address = string.Empty;
        PostalCode = string.Empty;
        Member = null!;
    }

    public MemberAddress(MemberAddress model) : base(model.Id)
    {
        City = model.City;
        Address = model.Address;
        PostalCode = model.PostalCode;
        Member = model.Member;
        MemberId = model.MemberId;
    }

    [Required(ErrorMessage = "شهر یک فیلد الزامی است")]
    [MaxLength(100, ErrorMessage = "نام شهر نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [DisplayName("شهر")]
    public string City { get; set; }

    [MaxLength(500, ErrorMessage = "آدرس نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [DisplayName("آدرس دقیق")]
    [Required(ErrorMessage = "آدرس یک فیلد الزامی است")]
    public string Address { get; set; }

    [MaxLength(10, ErrorMessage = "کد پستی حتما باید {1} داشته باشد.")]
    [MinLength(10,ErrorMessage ="کد پستی حتما باید {1} داشته باشد.")]
    [StringLength(10,ErrorMessage ="کد پستی حتما باید {1} داشته باشد.")]
    [DisplayName("کد پستی")]
    public string PostalCode { get; set; }

    [Required(ErrorMessage = "عضو نمی‌تواند خالی باشد.")]
    public Member Member { get; set; }

    public int MemberId { get; set; }
}
