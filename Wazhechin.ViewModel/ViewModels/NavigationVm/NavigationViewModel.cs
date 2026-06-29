using System.Collections.ObjectModel;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Base.Constants;
using Wazhechin.ViewModel.Event;
using Wazhechin.ViewModel.ViewModels.AuthorVm;
using Wazhechin.ViewModel.ViewModels.BookVm;
using Wazhechin.ViewModel.ViewModels.CategoryVm;
using Wazhechin.ViewModel.ViewModels.DashboardVm;
using Wazhechin.ViewModel.ViewModels.MemberVm;

namespace Wazhechin.ViewModel.ViewModels.NavigationVm;

public interface INavigationViewModel
{
    void Load();
}

public class NavigationViewModel(IEventAggregator eventAggregator) : Observable, INavigationViewModel
{
    private ObservableCollection<NavigationItem> _navigationItems = [];
    private NavigationItem? _selectedItem;

    // Its important to be a full property to refresh ui menu
    public ObservableCollection<NavigationItem> NavigationItems
    {
        get => _navigationItems;
        private set => SetProperty(ref _navigationItems, value);
    }
    public NavigationItem? SelectedNavigationItem
    {
        get => _selectedItem;
        set
        {
            if (value == _selectedItem) return;
            SetProperty(ref _selectedItem, value);
            OnNavigationItemChanged(_selectedItem);
        }
    }

    private void OnNavigationItemChanged(object? args)
    {
        if (args is NavigationItem e)
            eventAggregator.GetEvent<NavigationItemChangedEvent>()
                .Publish(new NavigationItemChangedEventArgs(e.TargetType));
    }
    public void Load() => FillNavigationItems();
    private void FillNavigationItems()
    {
        NavigationItems =
        [
           new NavigationItem("داشبرد", Symbol.SquarePollVerticalSolid, typeof(DashboardViewModel)),
           new NavigationItem("اعضا", Symbol.UserGroupSolid, typeof(MemberListViewModel)),
           new NavigationItem("کتاب ها",Symbol.BookOpenSolid,typeof(BookListViewModel)),
           new NavigationItem("دسته بندی های کتاب ها",Symbol.BookBookmarkSolid,typeof(BookCategoryListViewModel)),
           new NavigationItem("نویسنده ها",Symbol.LayerGroupSolid,typeof(AuthorListViewModel)),
        ];
    }
}