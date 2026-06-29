using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.Model.Base;

namespace Wazhechin.Model;

public class Loan:BaseEntity
{
    public Loan()
    {
        LoanDate = DateTime.Now;
        ReturnDate = null;
        Book = null!;
        Member = null!;
    }

    public Loan(Loan model) : this()
    {
        LoanDate = model.LoanDate;
        ReturnDate = model.ReturnDate;
        BookId = model.BookId;
        Book = model.Book;
        MemberId = model.MemberId;
        Member = model.Member;
    }

    [Required(ErrorMessage = "تاریخ امانت نمی‌تواند خالی باشد.")]
    [DisplayName("تاریخ دریافت")]
    public DateTime LoanDate { get; set; }
    [DisplayName("تاریخ برگشت")]
    public DateTime? ReturnDate { get; set; }
    
    public bool IsReturned => ReturnDate.HasValue;

    public bool IsOverdue =>
        (IsReturned && (ReturnDate!.Value - LoanDate).TotalDays > 14)
        || (!IsReturned && (DateTime.Now - LoanDate).TotalDays > 14);

    public int OverdueDays => IsOverdue
        ? (int)(
            IsReturned
                ? (ReturnDate!.Value - LoanDate).TotalDays - 14
                : (DateTime.Now - LoanDate).TotalDays - 14)
        : 0;

    [Required(ErrorMessage = "شناسه کتاب نمی‌تواند خالی باشد.")]
    public int BookId { get; set; }

    public Book Book { get; set; }

    [Required(ErrorMessage = "شناسه عضو نمی‌تواند خالی باشد.")]
    public int MemberId { get; set; }

    public Member Member { get; set; }
}