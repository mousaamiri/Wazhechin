using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.Interfaces.Author;
using Wazhechin.ViewModel.Interfaces.Book;
using Wazhechin.ViewModel.Interfaces.Category;
using Wazhechin.ViewModel.Interfaces.Lending;
using Wazhechin.ViewModel.Interfaces.Member;
using Wazhechin.ViewModel.ViewModels.AuthorVm;
using Wazhechin.ViewModel.ViewModels.BookVm;
using Wazhechin.ViewModel.ViewModels.CategoryVm;
using Wazhechin.ViewModel.ViewModels.DashboardVm;
using Wazhechin.ViewModel.ViewModels.MemberVm;

namespace Wazhechin.ViewModel.Helper;

public interface IViewModelFactory
{
    IViewModelBase Create(Type vmType);
}

public class ViewModelFactory : IViewModelFactory
{
    private readonly Dictionary<string, Func<IViewModelBase>> _viewModelFactories;

    public ViewModelFactory(
        Func<IDashboardViewModel> dashboardCreator,
        Func<IBookListViewModel> booksListCreator,
        Func<IAuthorListViewModel> authorListCreator,
        Func<IBookCategoryListViewModel> bookCategoryListCreator,
        Func<ILendingListViewModel> lendingListCreator,
        Func<IMemberListViewModel> memberListCreator)
    {
        _viewModelFactories = new Dictionary<string, Func<IViewModelBase>>();
        _viewModelFactories.Add(nameof(DashboardViewModel), dashboardCreator);
        _viewModelFactories.Add(nameof(BookListViewModel), booksListCreator);
        _viewModelFactories.Add(nameof(AuthorListViewModel), authorListCreator);
        _viewModelFactories.Add(nameof(BookCategoryListViewModel), bookCategoryListCreator);
        _viewModelFactories.Add(nameof(MemberListViewModel), memberListCreator);
    }

    public IViewModelBase Create(Type vmType)
    {
        if (!_viewModelFactories.TryGetValue(vmType.Name,out var factory))
            throw new ArgumentException($"ViewModel with name {vmType.FullName} is not registered.",
                nameof(vmType.Name));
        return factory();
    }
}