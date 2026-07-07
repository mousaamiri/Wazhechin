using Wazhechin.Model.Dto;

namespace Wazhechin.Service.Interface;

public interface IDashboardService
{
    Task<int> AllBooksCountAsync();
    Task<int> AllAuthorsCountAsync();
    Task<int> AllCategoriesCountAsync();
    Task<int> AllBooksOnLoanCountAsync();
    Task<int> AllMembersCountAsync();
    Task<List<DashboardDto>> MembersWithLendingsAsync();
}