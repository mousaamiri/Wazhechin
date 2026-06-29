using Wazhechin.Model;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces.Author;
using Wazhechin.ViewModel.Service;

namespace Wazhechin.ViewModel.ViewModels.AuthorVm;

public class AuthorListViewModel : ListViewModelBase<Author>, IAuthorListViewModel
{
	public AuthorListViewModel(
		IDetailViewModelFactory detailViewModelFactory
		, IWindowDialogService winService
		, IMessageService msgService
		, IAuthorService service
		) 
		: base(detailViewModelFactory, 
			winService
			, msgService
			, service
			,nameof(AuthorDetailViewModel))
	{
	}
	protected override void SetFilter()
	{
		SetFilterPredicate((author, searchText) =>
			string.IsNullOrWhiteSpace(searchText) ||
			author.FirstName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
			author.LastName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
			author.FullName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
			(author.Pseudonym != null && author.Pseudonym.Contains(searchText, StringComparison.OrdinalIgnoreCase)));
	}
}