namespace Wazhechin.Model.Dto;

public class LookupItem(string displayMember, int id)
{
    public int Id { get; set; } = id;
    public string DisplayMember { get; set; } = displayMember;
}