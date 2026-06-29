using Wazhechin.Model;
using Wazhechin.Model.Dto;

namespace Wazhechin.Data.Repositories.Interfaces;

public interface IBookCategoryRepository:  IBaseRepository<BookCategory>
{
   Task<bool> HasReferencedByAnyBookAsync(int categoryId);
   Task<BookCategory> GetBookCategoryAsync(int bookId);
}