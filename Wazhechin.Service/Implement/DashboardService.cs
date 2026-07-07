using Wazhechin.Data.Repositories.Interfaces;
using Wazhechin.Data.Repositories.UnitOfWork;
using Wazhechin.Model.Dto;
using Wazhechin.Service.Interface;

namespace Wazhechin.Service.Implement;

public class DashboardService(IUnitOfWork unitOfWork) : IDashboardService
{
    private readonly IDashboardRepository _repo = unitOfWork.GetCustomRepository<IDashboardRepository>();

    public async Task<int> AllBooksCountAsync() 
        => await _repo.AllBooksCountAsync();

    public async Task<int> AllAuthorsCountAsync()
        => await _repo.AllAuthorsCountAsync();

    public async Task<int> AllCategoriesCountAsync() 
        => await _repo.AllCategoriesCountAsync();

    public async Task<int> AllBooksOnLoanCountAsync() 
        => await _repo.AllBooksOnLoanCountAsync();

    public async Task<int> AllMembersCountAsync() 
        => await _repo.AllMembersCountAsync();

    public async Task<List<DashboardDto>> MembersWithLendingsAsync() 
        => await _repo.MembersWithLendingsAsync();
}