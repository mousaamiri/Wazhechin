using Wazhechin.Model;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Interfaces.Category;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.Wrapper;

namespace Wazhechin.ViewModel.ViewModels.CategoryVm;

public class BookCategoryDetailViewModel: DetailViewModelBase<BookCategory,BookCategoryWrapper>, 
    IBookCategoryDetailViewModel
{
    public BookCategoryDetailViewModel(IBookCategoryService serviceProvider,
        IMessageService msgService) : 
        base(serviceProvider,msgService)
    {
    }

    #region Protected Methods

    /// <inheritdoc />
    protected override BookCategory CreateNewEntity() => new();

    #endregion
}