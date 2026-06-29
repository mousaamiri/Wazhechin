namespace Wazhechin.Model.Dto;

public class MemberLendingDto(Member member) : LookupItem(member.FullName,member.Id)
{
    public byte AllBorrowedBooks { get; set; } = (byte)member.Loans.Count;
}