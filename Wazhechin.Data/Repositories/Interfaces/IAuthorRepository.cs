using Wazhechin.Model;
using Wazhechin.Model.Dto;

namespace Wazhechin.Data.Repositories.Interfaces;

public interface IAuthorRepository:IBaseRepository<Author>
{

    Task<List<Book>> GetAllBooksAsync();
}