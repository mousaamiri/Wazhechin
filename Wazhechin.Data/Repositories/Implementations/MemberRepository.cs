using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Model;

namespace Wazhechin.Data.Repositories.Implementations;

public class MemberRepository(WazhechinDbContext context) : BaseRepository<Member>(context), IMemberRepository
{
    public async Task<Member?> GetByIdAsync(int entityId, params Expression<Func<Member, object>>[] includes)
    {
        var query = Context.Set<Member>().AsNoTracking();
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.FirstOrDefaultAsync(e => e.Id == entityId);
    }

    public async Task<List<Book>> GetAllBooksAsync(int memberId)
    {
        var member = await Context.Set<Member>()
            .AsNoTracking()
            .Include(m => m.Loans)
            .ThenInclude(l => l.Book)
            .FirstOrDefaultAsync(m => m.Id == memberId);

        return member?.Loans
            .Where(l => l.ReturnDate == null)
            .Select(l => l.Book)
            .ToList() ?? new List<Book>();
    }

    public async Task<Result> LendBookAsync(int memberId, int bookId)
    {
        try
        {
            var member = await Context.Set<Member>()
                .Include(m => m.Loans)
                .FirstOrDefaultAsync(m => m.Id == memberId);
            if (member == null)
                return Result.Failure("عضو یافت نشد.");

            var book = await Context.Set<Book>().FindAsync(bookId);
            if (book == null)
                return Result.Failure("کتاب یافت نشد.");

            if (book.Stock <= 0)
                return Result.Failure("کتاب موجود نیست.");

            var isBookLent = await Context.Set<Loan>()
                .AnyAsync(l => l.BookId == bookId && l.ReturnDate == null);
            if (isBookLent)
                return Result.Failure("کتاب قبلاً امانت داده شده است.");

            var lending = new Loan
            {
                MemberId = memberId,
                BookId = bookId,
                LoanDate = DateTime.UtcNow,
                ReturnDate = null
            };

            book.Stock--; 
            Context.Set<Loan>().Add(lending);
            await Context.SaveChangesAsync();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در امانت دادن کتاب: {ex.Message}");
        }
    }

    public async Task<Result> ReturnBookAsync(int memberId, int bookId)
    {
        try
        {
            var lending = await Context.Set<Loan>()
                .FirstOrDefaultAsync(l => l.MemberId == memberId && l.BookId == bookId && l.ReturnDate == null);
            if (lending == null)
                return Result.Failure("امانت برای این عضو و کتاب یافت نشد.");

            var book = await Context.Set<Book>().FindAsync(bookId);
            if (book == null)
                return Result.Failure("کتاب یافت نشد.");

            lending.ReturnDate = DateTime.UtcNow;
            book.Stock++;
            Context.Entry(lending).State = EntityState.Modified;
            await Context.SaveChangesAsync();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در بازگشت کتاب: {ex.Message}");
        }
    }

    public new async Task<Result> DeleteAsync(int entityId)
    {
        try
        {
            var entity = await GetByIdAsync(entityId);
            if (entity == null) return Result.Failure("موجودیت یافت نشد.");
            await DeleteLoansAsync(entity.Loans);
            Context.Members.Remove(entity);
            await SaveChangesAsync();
            return Result.Success();
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در حذف: {ex.Message}");
        }
    }

    private async Task DeleteLoansAsync(List<Loan> entityLoans)
    {
        var activeLoans = entityLoans.Where(l => l.ReturnDate == null).ToList();
        foreach (var loan in activeLoans)
        {
            var book = await Context.Set<Book>().FindAsync(loan.BookId);
            if (book != null)
            {
                book.Stock++;
                Context.Entry(book).State = EntityState.Modified;
            }
        }
        Context.Set<Loan>().RemoveRange(activeLoans);
    }

    public async Task<Result> HasActiveLoansAsync(int memberId)
    {
        return await Context.Loans.AnyAsync(x=>x.MemberId == memberId && x.ReturnDate == null)
            ? Result.Success("امانت فعالی برای این عضو وجود دارد.")
            : Result.Failure("هیچ امانت فعال یافت نشد");
    }
}