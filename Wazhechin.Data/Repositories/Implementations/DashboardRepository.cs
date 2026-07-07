using Microsoft.EntityFrameworkCore;
using Wazhechin.Data.ContextDb;
using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Model.Dto;

namespace Wazhechin.Data.Repositories.Implementations;

public class DashboardRepository(WazhechinDbContext context) : IDashboardRepository
{
    public async Task<int> AllBooksCountAsync() => await context.Books.AsNoTracking().CountAsync();

    public async Task<int> AllAuthorsCountAsync() => await context.Authors.AsNoTracking().CountAsync();

    public async Task<int> AllCategoriesCountAsync() => await context.BookCategories.AsNoTracking().CountAsync();

    public async Task<int> AllBooksOnLoanCountAsync() =>
        await context.Loans.AsNoTracking().CountAsync();

    public async Task<int> AllMembersCountAsync() => await context.Members.AsNoTracking().CountAsync();

    public async Task<List<DashboardDto>> MembersWithLendingsAsync()
    {
        var members = await context.Members
            .Include(m => m.Loans)
            .ThenInclude(l => l.Book)
            .AsNoTracking()
            .Where(m => m.Loans.Any()) // فقط اعضایی که کتاب دارند
            .ToListAsync();

        var dashList = new List<DashboardDto>();

        foreach (var member in members)
        {
            var distinctBooks = member.Loans
                .Select(l => l.Book)
                .GroupBy(b => b.Id)
                .Select(g => g.First())
                .ToList();

            var dashInfo = new DashboardDto(member.FullName, distinctBooks.Count, member.Id);

            foreach (var book in distinctBooks)
            {
                dashInfo.LentBooks.Add(new LookupItem(book.Title, book.Id));
            }

            dashList.Add(dashInfo);
        }
        return dashList;
    }
}