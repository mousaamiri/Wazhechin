using Wazhechin.Model.Dto;

namespace Wazhechin.Data.Repositories.Interfaces;

public interface IDashboardRepository
{
    Task<int> AllBooksCountAsync();
    Task<int> AllAuthorsCountAsync();
    Task<int> AllCategoriesCountAsync();
    Task<int> AllBooksOnLoanCountAsync();
    Task<int> AllMembersCountAsync();
    Task<List<DashboardDto>> MembersWithLendingsAsync();
}