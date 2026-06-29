using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Data.Repositories.UnitOfWork;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;

namespace Wazhechin.Service.Implement;

public class BookService(IUnitOfWork uof):ServiceBase<Book,IBookRepository>(uof),IBookService
{
    
    public override async Task<IEnumerable<Book>> GetAllAsync() 
        => await Repo.GetAllAsync();

    public override async Task<Book?> GetByIdAsync(int id)
        => await Repo.GetByIdAsync(id,x
            =>x.Include(t=>t.BookAuthors)
                .ThenInclude(t=>t.Author));

    public override async Task<Result> UpdateAsync(Book? entity)
    {
        if(entity is null)
            return Result.Failure("کتاب نمیتواند نال باشد");
        
        var bookAuthorRepo = uof.GetCustomRepository<IBookAuthorRepository>();
        await bookAuthorRepo.DeleteAllByBookIdAsync(entity.Id,entity.BookAuthors);
        return await base.UpdateAsync(entity);
    }
    public override async Task<Result> CreateAsync(Book? entity)
    {
        if(entity is null)
            return Result.Failure("کتاب نمیتواند نال باشد");
        
        var book = await GetByIdAsync(entity.Id);
        if(book?.BookCategoryId == null)
            return Result.Failure("این کتاب فاقد دسته بندی است، و به درستی تعریف نشده است.");
        
        foreach (var ba in entity?.BookAuthors!)
        {
            ba.Book = null;
            ba.Author = null;
        }
        return await base.CreateAsync(entity);
    }
}