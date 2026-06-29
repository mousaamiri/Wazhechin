using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.Interfaces.Author;
using Wazhechin.ViewModel.Interfaces.Book;
using Wazhechin.ViewModel.Interfaces.Category;
using Wazhechin.ViewModel.Interfaces.Lending;
using Wazhechin.ViewModel.Interfaces.Member;
using Wazhechin.ViewModel.ViewModels.BookVm;
using Wazhechin.ViewModel.ViewModels.CategoryVm;
using Wazhechin.ViewModel.ViewModels.MemberVm;
using AuthorDetailViewModel = Wazhechin.ViewModel.ViewModels.AuthorVm.AuthorDetailViewModel;

namespace Wazhechin.ViewModel.Helper;

public interface IDetailViewModelFactory
{
    IDetailViewModel Create(string viewModelName);
}

public class DetailViewModelFactory : IDetailViewModelFactory
{
    private readonly Dictionary<string, Func<IDetailViewModel>> _viewModelFactories;

    public DetailViewModelFactory(
        Func<IBookDetailViewModel> bookDetailViewModelCreator,
        Func<IAuthorDetailViewModel> authorDetailViewModelCreator,
        Func<IMemberDetailViewModel> memberDetailViewModelCreator,
        Func<ILendingDetailViewModel> lendingDetailViewModelCreator,
        Func<IBookCategoryDetailViewModel> bookCategoryDetailViewModelCreator)
    {
        _viewModelFactories = new Dictionary<string, Func<IDetailViewModel>>();
        _viewModelFactories.Add(nameof(BookDetailViewModel), bookDetailViewModelCreator);
        _viewModelFactories.Add(nameof(AuthorDetailViewModel), authorDetailViewModelCreator);
        _viewModelFactories.Add(nameof(MemberDetailViewModel), memberDetailViewModelCreator);
        _viewModelFactories.Add(nameof(BookCategoryDetailViewModel), bookCategoryDetailViewModelCreator);
        
    }
    public IDetailViewModel Create(string viewModelName)
    {
        if (!_viewModelFactories.TryGetValue(viewModelName, out var factory))
            throw new ArgumentException($"ViewModel with name {viewModelName} is not registered.",
                nameof(viewModelName));
        
        return factory();
    }
}