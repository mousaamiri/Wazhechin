namespace Wazhechin.Model.Dto;

public class BookDto(Book entity) : LookupItem(entity.Title, entity.Id)
{
    public string Isbn { get; set; } = entity.Isbn;
}