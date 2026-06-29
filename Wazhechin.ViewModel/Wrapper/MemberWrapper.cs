using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Wazhechin.Model;

namespace Wazhechin.ViewModel.Wrapper;

public class MemberWrapper : ModelWrapper<Member>
{
    private MemberAddressWrapper _memberAddress;

    public MemberWrapper(Member model) : base(model)
    {
    }

    protected override void InitializeComplexProperties(Member model)
    {
        if (model.MemberAddress == null)
            throw new ArgumentException("MemberAddress cannot be null.",nameof(model.MemberAddress));

        MemberAddress = new MemberAddressWrapper(model.MemberAddress);
        RegisterComplexProperties(MemberAddress);
    }

    protected override void InitializeCollectionProperties(Member model)
    {
        if (model.Loans == null)
            throw new ArgumentException("Loans cannot be null.",nameof(model.Loans));
        Loans = new ChangeTrackingCollection<LoanWrapper>(model.Loans.Select(x => new LoanWrapper(x)));
        RegisterCollectionProperties(Loans,model.Loans);
    }
    public int Id
    {
        get => GetValue<int>();
        set => SetValue(value);
    }
    public int IdOriginalValue => GetOriginalValue<int>(nameof(Id));
    public bool IdIsChanged => GetIsChanged(nameof(Id));
    [Required(ErrorMessage = "نام نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "نام باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("نام")]
    public string FirstName
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public bool FirstNameIsChanged => GetIsChanged(nameof(FirstName));
    public string FirstNameOriginalValue => GetOriginalValue<string>(nameof(FirstName));
  
    [Required(ErrorMessage = "نام خانوادگی نمی‌تواند خالی باشد.")]
    [MaxLength(50, ErrorMessage = "نام خانوادگی نمی‌تواند بیش از {1} کاراکتر باشد.")]
    [MinLength(3, ErrorMessage = "نام خانوادگی باید حداقل {1} کاراکتر باشد.")]
    [DisplayName("نام خانوادگی")]
    public string LastName
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public string LastNameOriginalValue => GetOriginalValue<string>(nameof(LastName));
    public bool LastNameIsChanged => GetIsChanged(nameof(LastName));
    
    [Required(ErrorMessage = "کد ملی نمی‌تواند خالی باشد.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "کد ملی باید 10 رقم باشد.")]
    [MaxLength(10, ErrorMessage = "کد ملی نمی‌تواند بیش از {1} رقم باشد.")]
    [DisplayName("کد ملی")]
    public string NationalCode
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public string NationalCodeOriginalValue => GetOriginalValue<string>(nameof(NationalCode));
    public bool NationalCodeIsChanged => GetIsChanged(nameof(NationalCode));
    
    [Required(ErrorMessage = "شماره موبایل نمی‌تواند خالی باشد.")]
    [Phone(ErrorMessage = "فرمت شماره موبایل معتبر نیست.")]
    [MaxLength(11, ErrorMessage = "شماره موبایل نمی‌تواند بیش از {1} رقم باشد.")]
    [DisplayName("موبایل")]
    public string Mobile
    {
        get => GetValue<string>();
        set => SetValue(value);
    }
    public string MobileOriginalValue => GetOriginalValue<string>(nameof(Mobile));
    public bool MobileIsChanged => GetIsChanged(nameof(Mobile));
    
    [DisplayName("نام کامل")]
    public string FullName
    {
        get => GetValue<string>();
    }
    public string FullNameOriginalValue => GetOriginalValue<string>(nameof(FullName));
    public bool FullNameIsChanged => GetIsChanged(nameof(FullName));
    
    public MemberAddressWrapper MemberAddress { get; set; }
    public ChangeTrackingCollection<LoanWrapper> Loans { get; set; }

    #region Validation

    public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        
        if (Loans.Count(x => x.ReturnDate==null)>3)
            yield return new ValidationResult("شما حداکثر میتوانید 3 امانت داشته باشید",
                [nameof(Loans)]);
        
    }

    #endregion
    #region Custom Properties

    [NotMapped]
    public IEnumerable<LoanWrapper> ActiveLoans => Loans?.Where(l => l.ReturnDate == null).ToList();

    [NotMapped]
    public IEnumerable<LoanWrapper> LoanHistory => Loans.ToList();

    [NotMapped]
    public IEnumerable<Book> CurrentlyLoanedBooks => ActiveLoans.Select(l => l.Book).ToList();
    [NotMapped]
    public IEnumerable<Book> LoanedBooksHistory => LoanHistory.Select(l => l.Book).ToList();

    #endregion
}