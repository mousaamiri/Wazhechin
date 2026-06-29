using Wazhechin.Model;
using Wazhechin.Service.Base;

namespace Wazhechin.Service.Interface;

public interface IAuthorService:IServiceBase<Author>
{
    Task<List<Book>> GetAllBooksAsync();
    
}