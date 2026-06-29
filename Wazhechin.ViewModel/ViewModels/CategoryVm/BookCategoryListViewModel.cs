using Wazhechin.Model;
using Wazhechin.Model.Dto;
using Wazhechin.Service.Interface;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces.Category;
using Wazhechin.ViewModel.Service;

namespace Wazhechin.ViewModel.ViewModels.CategoryVm;

public class BookCategoryListViewModel : ListViewModelBase<BookCategory>,
    IBookCategoryListViewModel
{
    public BookCategoryListViewModel(IDetailViewModelFactory detailViewModelFactory, IWindowDialogService winService,
        IBookCategoryService service, IMessageService msgService)
        : base(detailViewModelFactory, winService
            , msgService
            , service
            ,nameof(BookCategoryDetailViewModel))
    {
    }

    protected override async Task DeleteCommandExecuted(object o)
    {
        if (o is not int entityId) return;
    
        var result =await MsgService.ShowWarning(
            "آیا مطمئن هستید می‌خواهید این کتاب را حذف کنید؟", 
            "حذف کتاب");
        
        if (result == MessageDialogResult.Yes)
        {
            var checkReferenceResult = await ((IBookCategoryService)Service).HasReferencedByAnyBookAsync(entityId);
            if (checkReferenceResult == true)
            {
                var newResult =await MsgService.ShowWarning(
                    "این دسته‌بندی کتاب توسط کتاب دیگری استفاده شده است. آیا مطمئن هستید می‌خواهید آن را حذف کنید؟",
                    "استفاده در کتاب دیگر");
                
                if (newResult == MessageDialogResult.No)
                {
                    return;
                }
            }
        
            var dbResult = await Service.DeleteAsync(entityId);
            if (dbResult.IsSuccess)
            {
                await LoadAsync();
            }
            else
            {
                MsgService.ShowError(dbResult.Message, "خطا در حذف کتاب");
            }
            
        }
    }
    protected override void SetFilter()
    {
        SetFilterPredicate((category, searchText) =>
            string.IsNullOrWhiteSpace(searchText) ||
            category.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
            (category.Description != null && category.Description.Contains(searchText, StringComparison.OrdinalIgnoreCase)));    
    }
}