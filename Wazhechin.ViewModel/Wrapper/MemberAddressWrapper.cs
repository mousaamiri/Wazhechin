using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model;

namespace Wazhechin.ViewModel.Wrapper;

public class MemberAddressWrapper:ModelWrapper<MemberAddress>
{
    public MemberAddressWrapper(MemberAddress model) : base(model)
    {
    }
    public int Id  {
        get => GetValue<int>();
        set => SetValue(value);
    }
    public bool IdIsChanged => GetIsChanged(nameof(Id));
    public int IdOriginalValue => GetOriginalValue<int>(nameof(Id));
    
    [Required(ErrorMessage = "شهر یک فیلد الزامی است")]
    [MaxLength(100, ErrorMessage = "نام شهر نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [DisplayName("شهر")]
    public string City  {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public bool CityIsChanged => GetIsChanged(nameof(City));
    public string CityOriginalValue => GetOriginalValue<string>(nameof(City));
   
    [MaxLength(500, ErrorMessage = "آدرس نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [DisplayName("آدرس دقیق")]
    [Required(ErrorMessage = "آدرس یک فیلد الزامی است")]
    public string Address  {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public bool AddressIsChanged => GetIsChanged(nameof(Address));
    public string AddressOriginalValue => GetOriginalValue<string>(nameof(Address));
   
    [MaxLength(10, ErrorMessage = "کد پستی حتما باید {1} داشته باشد.")]
    [MinLength(10,ErrorMessage ="کد پستی حتما باید {1} داشته باشد.")]
    [StringLength(10,ErrorMessage ="کد پستی حتما باید {1} داشته باشد.")]
    [DisplayName("کد پستی")]
    public string PostalCode  {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public bool PostalCodeIsChanged => GetIsChanged(nameof(PostalCode));
    public string PostalCodeOriginalValue => GetOriginalValue<string>(nameof(PostalCode));
}