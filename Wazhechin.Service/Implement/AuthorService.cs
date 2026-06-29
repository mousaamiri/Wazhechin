using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Data.Repositories.UnitOfWork;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;

namespace Wazhechin.Service.Implement;

public class AuthorService(IUnitOfWork uof) 
    : ServiceBase<Author,IAuthorRepository>(uof), IAuthorService
{
    public override Task<IEnumerable<Author>> GetAllAsync() 
        => Repo.GetAllAsync();

    public async Task<List<Book>> GetAllBooksAsync() 
        => await Repo.GetAllBooksAsync();

    public override async Task<Author?> GetByIdAsync(int id)
        => await Repo.GetByIdAsync(id,x
            =>x.Include(t=>t.BookAuthors)
                .ThenInclude(t=>t.Book));
    
    public override async Task<Result> UpdateAsync(Author? entity)
    {
        if(entity is null)
            return Result.Failure("نویسنده نمیتواند نال باشد");
        var bookAuthorRepo = uof.GetCustomRepository<IBookAuthorRepository>();
        await bookAuthorRepo.DeleteAllByAuthorIdAsync(entity.Id,entity.BookAuthors);
        return await base.UpdateAsync(entity);
    }

    public override async Task<Result> CreateAsync(Author? entity)
    {
        foreach (var ba in entity?.BookAuthors!)
        {
            ba.Book = null;
            ba.Author = null;
        }
        return await base.CreateAsync(entity);
    }
}