using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Model;
using Wazhechin.Model.Dto;

namespace Wazhechin.Data.Repositories.Implementations;

public class BookCategoryRepository(WazhechinDbContext context)
    : BaseRepository<BookCategory>(context), IBookCategoryRepository
{
    public async Task<bool> HasReferencedByAnyBookAsync(int categoryId)
    {
        return await Context.Books.AnyAsync(x => x.BookCategoryId == categoryId);
    }


    public async Task<BookCategory?> GetBookCategoryAsync(int bookId)
    {
        if (bookId <= 0)
            throw new ArgumentException("شناسه کتاب باید بزرگتر از صفر باشد", nameof(bookId));
        try
        {
            return await Context.BookCategories
                .Include(bc => bc.Books)
                .AsNoTracking()
                .SingleOrDefaultAsync(bc => bc.Books.Any(b => b.Id == bookId));
        }
        catch (Exception e)
        {
            throw new Exception("دسته بندی مناسب برای این کتاب یافت نشد");
        }
    }
}