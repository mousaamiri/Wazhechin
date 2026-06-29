namespace Wazhechin.Model.Dto;

public abstract class MemberAddressDto(MemberAddress memberAddress):LookupItem(memberAddress.Address,memberAddress.Id)
{
    public string City { get; set; }=memberAddress.City;
    public string PostalCode { get; set; }=memberAddress.PostalCode;
}