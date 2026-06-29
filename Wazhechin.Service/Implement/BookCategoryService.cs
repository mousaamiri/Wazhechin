using Microsoft.EntityFrameworkCore;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Data.Repositories.UnitOfWork;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Interface;

namespace Wazhechin.Service.Implement;

public class BookCategoryService(IUnitOfWork uof)
    :ServiceBase<BookCategory,IBookCategoryRepository>(uof),IBookCategoryService
{
    // public override Task<IEnumerable<BookCategory>> GetAllAsync() 
    //     => Repo.GetAllAsync(x=>x.Books);

    public override Task<BookCategory?> GetByIdAsync(int id)
        => Repo.GetByIdAsync(id,x =>
            x.Include(l=>l.Books));

    public async Task<bool> HasReferencedByAnyBookAsync(int categoryId) 
        => await Repo.HasReferencedByAnyBookAsync(categoryId);

    public async Task<BookCategory> GetBookCategoryAsync(int bookId)
        => await Repo.GetBookCategoryAsync(bookId);
}                   