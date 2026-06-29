using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Model;

namespace Wazhechin.Data.Repositories.Implementations;

public class BookAuthorRepository(WazhechinDbContext context) : IBookAuthorRepository
{

    /// <inheritdoc />
    public async Task<Result<IEnumerable<BookAuthor>>> GetAllByAuthorIdAsync(int authorId)
    {
        try
        {
            var list = await context.BookAuthors
                                     .Include(ba => ba.Book)
                                     .Where(ba => ba.AuthorId == authorId)
                                     .ToListAsync();

            return Result<IEnumerable<BookAuthor>>.Success(list, "داده‌ها با موفقیت دریافت شدند.");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<BookAuthor>>.Failure($"خطا در دریافت داده‌ها: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<BookAuthor>>> GetAllByBookIdAsync(int bookId)
    {
        try
        {
            var list = await context.BookAuthors
                                     .Include(ba => ba.Author)
                                     .Where(ba => ba.BookId == bookId)
                                     .ToListAsync();

            return Result<IEnumerable<BookAuthor>>.Success(list, "داده‌ها با موفقیت دریافت شدند.");
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<BookAuthor>>.Failure($"خطا در دریافت داده‌ها: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<BookAuthor>> CreateAsync(BookAuthor entity)
    {
        try
        {
            await context.BookAuthors.AddAsync(entity);
            var saveResult = await SaveChangesAsync();
            if (!saveResult.IsSuccess)
                return Result<BookAuthor>.Failure(saveResult.Message);

            return Result<BookAuthor>.Success(entity, "رابطه کتاب و نویسنده با موفقیت ایجاد شد.");
        }
        catch (Exception ex)
        {
            return Result<BookAuthor>.Failure($"خطا در ایجاد رابطه: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result> UpdateAsync(BookAuthor entity)
    {
        try
        {
            var existing = await context.BookAuthors.FindAsync(entity.BookId, entity.AuthorId);
            if (existing == null)
                return Result.Failure("رابطه مورد نظر یافت نشد.");

            // Update properties if needed (usually for link tables might not have extra fields)
            existing.BookId = entity.BookId;
            existing.AuthorId = entity.AuthorId;

            context.BookAuthors.Update(existing);
            return await SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در به‌روزرسانی رابطه: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(int bookId, int authorId)
    {
        try
        {
            var entity = await context.BookAuthors.FindAsync(bookId,authorId);
            if (entity == null)
                return Result.Failure("رابطه مورد نظر یافت نشد.");

            context.BookAuthors.Remove(entity);
            return await SaveChangesAsync();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در حذف رابطه: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result> SaveChangesAsync()
    {
        try
        {
            var changes = await context.SaveChangesAsync();
            if (changes > 0)
                return Result.Success("تغییرات با موفقیت ذخیره شدند.");

            return Result.Failure("تغییری برای ذخیره وجود نداشت.");
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در ذخیره تغییرات: {ex.Message}");
        }
    }
    /// <inheritdoc />
    public async Task<Result> DeleteAllByBookIdAsync(int bookId, List<BookAuthor> newItems)
    {
        try
        {
            var result = await GetAllByBookIdAsync(bookId);
            return await RefreshBookAuthorTable(newItems, result);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return Result.Failure("خطا در پردازش لیست حذف و اضافه");
        }
    }
    /// <inheritdoc />
    public async Task<Result> DeleteAllByAuthorIdAsync(int authorId, List<BookAuthor> newItems)
    {
        try
        {
            var result = await GetAllByAuthorIdAsync(authorId);
            return await RefreshBookAuthorTable(newItems, result);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            return Result.Failure("خطا در پردازش لیست حذف و اضافه");
        }
    }

    private async Task<Result> RefreshBookAuthorTable(List<BookAuthor> newItems, Result<IEnumerable<BookAuthor>> result)
    {
        if (!result.IsSuccess || result.Value == null)
            return Result.Failure(result.Message);

        var currentItems = result.Value;

        var removedItems = currentItems
            .Where(x => !newItems.Any(t => t.AuthorId == x.AuthorId && t.BookId == x.BookId))
            .ToList();

        var addedItems = newItems
            .Where(x => !currentItems.Any(t => t.AuthorId == x.AuthorId && t.BookId == x.BookId))
            .ToList();
            
        foreach (var item in removedItems)
        {
            context.BookAuthors.Remove(item);
        }
        foreach (var item in addedItems)
        {
            item.Author = null;
            item.Book = null;
            context.BookAuthors.Add(item);
        }

        await SaveChangesAsync();
        return Result.Success("تغییرات با موفقیت ثبت شدند");
    }
}
