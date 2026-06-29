using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Model;
using Wazhechin.Model.Dto;

namespace Wazhechin.Data.Repositories.Implementations;

public class AuthorRepository(WazhechinDbContext context) :BaseRepository<Author>(context),IAuthorRepository
{
 
    public async Task<List<Book>> GetAllBooksAsync() 
        => await Context.Books.ToListAsync();
    
}