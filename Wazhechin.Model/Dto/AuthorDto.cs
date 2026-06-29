namespace Wazhechin.Model.Dto;

public class AuthorDto(Author author) 
    :LookupItem(author.FullName, author.Id)
{
}