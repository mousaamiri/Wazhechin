using Microsoft.EntityFrameworkCore;
using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Model;
using Wazhechin.Model.Dto;

namespace Wazhechin.Data.Repositories.Implementations;

public class BookRepository(WazhechinDbContext context) :BaseRepository<Book>(context), IBookRepository
{
  
}