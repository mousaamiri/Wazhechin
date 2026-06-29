namespace Wazhechin.Model.Dto;

public class BookCategoryDto(BookCategory category) :LookupItem(category.Title, category.Id)
{
  
}