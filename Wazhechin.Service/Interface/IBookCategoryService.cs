using System.Collections;
using Wazhechin.Model;
using Wazhechin.Service.Base;

namespace Wazhechin.Service.Interface;

public interface IBookCategoryService:IServiceBase<BookCategory>
{
    Task<bool> HasReferencedByAnyBookAsync(int categoryId);
    Task<BookCategory> GetBookCategoryAsync(int bookId);
}