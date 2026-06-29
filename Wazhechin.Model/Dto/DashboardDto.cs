namespace Wazhechin.Model.Dto;

public class DashboardDto(string displayMember, int lentBooksCount, int id) : LookupItem(displayMember, id)
{
    public int LentBooksCount { get; set; } = lentBooksCount;
    public List<LookupItem> LentBooks { get; set; } = [];
}