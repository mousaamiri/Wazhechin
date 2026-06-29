using Wazhechin.Data.ContextDb;
using Microsoft.EntityFrameworkCore;
using Wazhechin.Common;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Model;

namespace Wazhechin.Data.Repositories.Implementations;

public class LoanRepository(WazhechinDbContext context) : ILoanRepository
{
    /// <inheritdoc />
    public async Task<Result> NewAsync(Loan loan)
    {
        try
        {
            await context.Loans.AddAsync(loan);
            await context.SaveChangesAsync();
            return Result.Success("امانت با موفقیت ثبت شد.");
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در ثبت امانت: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result> ReturnAsync(int loanId)
    {
        try
        {
            var loan = await context.Loans.FindAsync(loanId);
            if (loan == null)
                return Result.Failure("امانت مورد نظر یافت نشد.");

            if (loan.IsReturned)
                return Result.Failure("این امانت قبلاً بازگردانده شده است.");

            loan.ReturnDate = DateTime.Now;
            await context.SaveChangesAsync();
            return Result.Success("امانت با موفقیت بازگردانده شد.");
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در ثبت برگشت امانت: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result> RenewAsync(int loanId)
    {
        try
        {
            var loan = await context.Loans.FindAsync(loanId);
            if (loan == null)
                return Result.Failure("امانت مورد نظر یافت نشد.");

            if (loan.IsReturned)
                return Result.Failure("امکان تمدید امانت بازگردانده‌شده وجود ندارد.");

            loan.LoanDate = DateTime.Now;
            await context.SaveChangesAsync();
            return Result.Success("امانت با موفقیت تمدید شد.");
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در تمدید امانت: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<Loan>>> GetAllAsync()
    {
        try
        {
            var loans = await context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .ToListAsync();

            return Result<IEnumerable<Loan>>.Success(loans);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Loan>>.Failure($"خطا در دریافت لیست امانت‌ها: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<Loan?>> GetByIdAsync(int loanId)
    {
        try
        {
            var loan = await context.Loans
                .Include(l => l.Book)
                .Include(l => l.Member)
                .FirstOrDefaultAsync(l => l.Id == loanId);

            return Result<Loan?>.Success(loan);
        }
        catch (Exception ex)
        {
            return Result<Loan?>.Failure($"خطا در دریافت امانت: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<Loan>>> GetOpenLoansByMemberIdAsync(int memberId)
    {
        try
        {
            var loans = await context.Loans
                .Where(l => l.MemberId == memberId && l.ReturnDate == null)
                .Include(l => l.Book)
                .ToListAsync();

            return Result<IEnumerable<Loan>>.Success(loans);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Loan>>.Failure($"خطا در دریافت امانت‌های باز عضو: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<Result<IEnumerable<Loan>>> GetOpenLoansByBookIdAsync(int bookId)
    {
        try
        {
            var loans = await context.Loans
                .Where(l => l.BookId == bookId && l.ReturnDate == null)
                .Include(l => l.Member)
                .ToListAsync();

            return Result<IEnumerable<Loan>>.Success(loans);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<Loan>>.Failure($"خطا در دریافت امانت‌های باز کتاب: {ex.Message}");
        }
    }

    /// <inheritdoc />
    public Task<Result> RefreshAsync()
    {
        try
        {
            context.ChangeTracker.Clear();
            return Task.FromResult(Result.Success("دیتابیس با موفقیت بروز شد."));
        }
        catch (Exception ex)
        {
            return Task.FromResult(Result.Failure($"خطا در بروز رسانی دیتابیس: {ex.Message}"));
        }
    }

    /// <inheritdoc />
    public async Task<Result> UpdateLoanByMemberAsync(int memberId, IEnumerable<Loan> loans)
    {
        var loansList = loans.ToList();

        if (loansList == null)
            return Result.Success("لیست امانت‌ها نال است، هیچ عملیاتی انجام نشد.");

        try
        {
            var currentLoans = await context.Loans
                .Where(l => l.MemberId == memberId && l.ReturnDate == null)
                .ToListAsync();

            var loansToReturn = currentLoans
                .Where(cl => loansList.All(l => l.BookId != cl.BookId))
                .ToList();

            foreach (var loan in loansToReturn)
            {
                loan.ReturnDate = DateTime.Now;
                await IncreaseBookStock(loan);
            }

            var loansToAdd = loansList
                .Where(l => currentLoans.All(cl => cl.BookId != l.BookId))
                .ToList();

            foreach (var loan in loansToAdd)
            {
                // Prevent circular references
                loan.Member = null;
                loan.Book = null;

                var stockResult = await DecreaseBookStock(loan);
                if (!stockResult.IsSuccess)
                    return stockResult;

                await context.Loans.AddAsync(loan);
            }

            await context.SaveChangesAsync();

            return Result.Success("همگام‌سازی امانت‌ها با موفقیت انجام شد.");
        }
        catch (Exception ex)
        {
            return Result.Failure($"خطا در همگام‌سازی امانت‌ها: {ex.Message}");
        }
    }

    private async Task<Result> DecreaseBookStock(Loan loan)
    {
        var book = await context.Books.FirstOrDefaultAsync(x => x.Id == loan.BookId);

        if (book == null)
            return Result.Failure("کتاب موردنظر یافت نشد.");

        if (book.Stock <= 0)
            return Result.Failure($"موجودی کتاب «{book.Title}» کافی نیست.");

        book.Stock--;
        return Result.Success();
    }

    private async Task IncreaseBookStock(Loan loan)
    {
        var book = await context.Books.FirstOrDefaultAsync(x => x.Id == loan.BookId);
        if (book != null)
            book.Stock++;
    }

}
