using Wazhechin.Model;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces.Member;
using Wazhechin.ViewModel.Service;

namespace Wazhechin.ViewModel.ViewModels.MemberVm;

public class MemberListViewModel : ListViewModelBase<Member>, IMemberListViewModel
{
	public MemberListViewModel(IDetailViewModelFactory detailViewModelFactory, IWindowDialogService winService,
		IMemberService service, IMessageService msgService)
		: base(detailViewModelFactory, winService, msgService,service, nameof(MemberDetailViewModel))
	{
	}

	protected override void SetFilter()
	{
		SetFilterPredicate((member,strText)=>
			string.IsNullOrWhiteSpace(strText) ||
			member.FirstName.Contains(strText, StringComparison.OrdinalIgnoreCase) ||
			member.LastName.Contains(strText, StringComparison.OrdinalIgnoreCase));
	}
}