namespace Wazhechin.ViewModel.Wrapper;

using Wazhechin.Model;
public class LoanWrapper : ModelWrapper<Loan>
{
    public LoanWrapper(Loan model) : base(model)
    {
    }

    //protected override void InitializeComplexProperties(Loan model)
    //{
    //    if (model.Book == null)
    //        throw new ArgumentNullException(nameof(model.Book));
    //    Book = new BookWrapper(model.Book);
    //    RegisterComplexProperties(Book);
        
    //    //Notice: we dont nee to create MemberWrapper again.
    //}

    public DateTime LoanDate
    {
        get => GetValue<DateTime>();
        set => SetValue(value);
    }
    public DateTime LoanDateOriginalValue => GetOriginalValue<DateTime>(nameof(LoanDate));
    public bool LoanDateIsChanged => GetIsChanged(nameof(LoanDate));

    public DateTime? ReturnDate
    {
        get => GetValue<DateTime?>();
        set => SetValue(value);
    }
    public DateTime? ReturnDateOriginalValue => GetOriginalValue<DateTime?>(nameof(ReturnDate));
    public bool ReturnDateIsChanged => GetIsChanged(nameof(ReturnDate));

    public bool IsOverdue
    {
        get => GetValue<bool>();
    }

    public bool IsReturned
    {
        get => GetValue<bool>();
    }

    public int BookId
    {
        get => GetValue<int>();
        set => SetValue(value);
    }
    public int BookIdOriginalValue => GetOriginalValue<int>(nameof(BookId));
    public bool BookIdIsChanged => GetIsChanged(nameof(BookId));

    public int MemberId
    {
        get => GetValue<int>();
        set => SetValue(value);
    }
    public int MemberIdOriginalValue => GetOriginalValue<int>(nameof(MemberId));
    public bool MemberIdIsChanged => GetIsChanged(nameof(MemberId));

    public Book Book
    {
        get => GetValue<Book>();
        set => SetValue(value);
    }
    public bool BookIsChanged => GetIsChanged(nameof(Book));
    public Book BookOriginalValue => GetOriginalValue<Book>(nameof(Book));
}