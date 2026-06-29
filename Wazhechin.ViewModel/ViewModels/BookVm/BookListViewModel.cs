using Wazhechin.Model;
using Wazhechin.Model.Dto;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces.Book;
using Wazhechin.ViewModel.Service;

namespace Wazhechin.ViewModel.ViewModels.BookVm;

public class BookListViewModel : ListViewModelBase<Book>, IBookListViewModel
{
	public BookListViewModel(IBookService service,
		IDetailViewModelFactory detailViewModelFactory,
		IWindowDialogService winService, IMessageService msgService) :
		base(detailViewModelFactory, winService
			, msgService
			, service
			,nameof(BookDetailViewModel))
	{
		
		
	}
	protected override void SetFilter()
	{
		SetFilterPredicate((book, searchText) =>
			string.IsNullOrWhiteSpace(searchText) ||
			book.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
			book.Isbn.Contains(searchText, StringComparison.OrdinalIgnoreCase));
	}
}