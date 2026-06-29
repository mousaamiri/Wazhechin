using Microsoft.Extensions.DependencyInjection;
using Wazhechin.Model;
using Wazhechin.Service.Base;
using Wazhechin.Service.Implement;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.Interfaces.Author;
using Wazhechin.ViewModel.Interfaces.Book;
using Wazhechin.ViewModel.Interfaces.Category;
using Wazhechin.ViewModel.Interfaces.Lending;
using Wazhechin.ViewModel.Interfaces.Member;
using Wazhechin.ViewModel.ViewModels;
using Wazhechin.ViewModel.ViewModels.Account;
using Wazhechin.ViewModel.ViewModels.AuthorVm;
using Wazhechin.ViewModel.ViewModels.BookVm;
using Wazhechin.ViewModel.ViewModels.CategoryVm;
using Wazhechin.ViewModel.ViewModels.DashboardVm;
using Wazhechin.ViewModel.ViewModels.MemberVm;
using Wazhechin.ViewModel.ViewModels.NavigationVm;
using Wazhechin.ViewModel.ViewModels.Options;
using Wazhechin.ViewModel.Wrapper;

namespace Wazhechin.ViewModel.DI;

public static class DependencyConfigForViewModelLayer
{
	public static void AddViewModelLayerServices(this IServiceCollection services)
	{
		// View Models
		services.AddTransient<IMainViewModel, MainViewModel>();
		services.AddTransient<INavigationViewModel, NavigationViewModel>();

		services.AddTransient<IDashboardViewModel, DashboardViewModel>();
		services.AddTransient<IBookListViewModel, BookListViewModel>();
		services.AddTransient<IAuthorListViewModel, AuthorListViewModel>();
		services.AddTransient<IBookCategoryListViewModel, BookCategoryListViewModel>();
		services.AddTransient<IMemberListViewModel, MemberListViewModel>();

		#region ViewModels
		// Register the generic ChooseItemsViewModel for Book entity
		services.AddTransient(typeof(ISelectItemsViewModel<>), typeof(SelectItemsViewModel<>));
		#endregion
		
		// Register Wrapper View Models
		services.AddTransient<BookWrapper>();
		services.AddTransient<AuthorWrapper>();
		services.AddTransient<BookCategoryWrapper>();
		//services.AddTransient<MemberLendingWrapper>();
		services.AddTransient<MemberWrapper>();
		//services.AddTransient<MemberAddressWrapper>();
		
		//Register Detail View Entity
		services.AddTransient<IBookDetailViewModel, BookDetailViewModel>();
		services.AddTransient<IAuthorDetailViewModel, AuthorDetailViewModel>();
		services.AddTransient<IBookCategoryDetailViewModel, BookCategoryDetailViewModel>();
		services.AddTransient<IMemberDetailViewModel, MemberDetailViewModel>();
		// Register Account ViewModel
		services.AddSingleton<AuthenticationViewModel>();

		//Register Event Aggregator
		services.AddSingleton<IEventAggregator, EventAggregator>();

		//// Register Services
		services.AddTransient<IBookService, BookService>();
		services.AddTransient<IServiceBase<Book>, BookService>();
		
		services.AddTransient<IAuthorService, AuthorService>();
		services.AddTransient<IServiceBase<Author>, AuthorService>();
		
		services.AddTransient<IBookCategoryService,BookCategoryService>();
		services.AddTransient<IServiceBase<BookCategory>, BookCategoryService>();
		
		services.AddTransient<IMemberService, MemberService>();
		services.AddTransient<IServiceBase<Member>, MemberService>();
		
		services.AddTransient<IBookAuthorService, BookAuthorService>();
		services.AddTransient<IDashboardService, DashboardService>();
		services.AddTransient<IAuthService, AuthService>();
		
		//// Register ViewModel Factory
		services.AddTransient<Func<IDashboardViewModel>>(ct => () => ct.GetRequiredService<IDashboardViewModel>());
		
		services.AddTransient<Func<IBookListViewModel>>(ct => () => ct.GetRequiredService<IBookListViewModel>());
		services.AddTransient<Func<IBookDetailViewModel>>(ct => () => ct.GetRequiredService<IBookDetailViewModel>());
		
		services.AddTransient<Func<IBookCategoryDetailViewModel>>(ct => () => ct.GetRequiredService<IBookCategoryDetailViewModel>());
		services.AddTransient<Func<IBookCategoryListViewModel>>(ct => () => ct.GetRequiredService<IBookCategoryListViewModel>());
		
		services.AddTransient<Func<ILendingDetailViewModel>>(ct => () => ct.GetRequiredService<ILendingDetailViewModel>());
		services.AddTransient<Func<ILendingListViewModel>>(ct => () => ct.GetRequiredService<ILendingListViewModel>());
		
		services.AddTransient<Func<IMemberDetailViewModel>>(ct => () => ct.GetRequiredService<IMemberDetailViewModel>());
		services.AddTransient<Func<IMemberListViewModel>>(ct => () => ct.GetRequiredService<IMemberListViewModel>());
		
		services.AddTransient<Func<IAuthorListViewModel>>(ct => () => ct.GetRequiredService<IAuthorListViewModel>());
		services.AddTransient<Func<IAuthorDetailViewModel>>(ct => () => ct.GetRequiredService<IAuthorDetailViewModel>());
		
		services.AddTransient<IViewModelFactory, ViewModelFactory>();

		// Register DetailViewModels
		services.AddTransient<IDetailViewModelFactory, DetailViewModelFactory>();
	}
}
