using System.Collections.ObjectModel;
using Wazhechin.Model.Dto;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Interfaces;

namespace Wazhechin.ViewModel.ViewModels.DashboardVm;

public class DashboardViewModel : Observable, IDashboardViewModel
{
    private readonly IDashboardService _dashboardService;
    private int _libraryBooksCount;
    private int _libraryMembersCount;
    private int _libraryCategoriesCount;
    private int _lentBooksCount;
    private ObservableCollection<DashboardDto> _membersWithLendings;

    public DashboardViewModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
        MembersWithLendings = new ObservableCollection<DashboardDto>();
    }

    public int LibraryBooksCount
    {
        get => _libraryBooksCount;
        set => SetProperty(ref _libraryBooksCount, value);
    }

    public int LibraryMembersCount
    {
        get => _libraryMembersCount;
        set => SetProperty(ref _libraryMembersCount, value);
    }

    public int LibraryCategoriesCount
    {
        get => _libraryCategoriesCount;
        set => SetProperty(ref _libraryCategoriesCount, value);
    }

    public int LentBooksCount
    {
        get => _lentBooksCount;
        set => SetProperty(ref  _lentBooksCount, value );
    }

    public ObservableCollection<DashboardDto> MembersWithLendings
    {
        get => _membersWithLendings;
        set=>SetProperty(ref _membersWithLendings, value);
    }

    public async Task LoadAsync()
    {
        LibraryBooksCount = await _dashboardService.AllBooksCountAsync();
        LibraryMembersCount = await _dashboardService.AllMembersCountAsync();
        LibraryCategoriesCount = await _dashboardService.AllCategoriesCountAsync();
        LentBooksCount = await _dashboardService.AllBooksOnLoanCountAsync();

        var list = await _dashboardService.MembersWithLendingsAsync();

        MembersWithLendings.Clear();
        MembersWithLendings = new ObservableCollection<DashboardDto>(list);
    }
}