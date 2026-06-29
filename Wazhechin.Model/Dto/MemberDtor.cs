namespace Wazhechin.Model.Dto;

public class MemberDto(Member member) :LookupItem(member.FullName, member.Id)
{
    public string NationalCode { get; set; } = member.NationalCode;
    public string Mobile { get; set; } = member.Mobile;
    
    public string? City { get; set; }= member.MemberAddress.City;
    public string? Address { get; set; }=member.MemberAddress.Address;
    public string? PostalCode { get; set; }=member.MemberAddress.PostalCode;
}