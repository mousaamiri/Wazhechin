using Wazhechin.Common;
using Wazhechin.Model;
using Wazhechin.Model.Base;
using Wazhechin.ViewModel.ViewModels.Options;

namespace Wazhechin.ViewModel.Service;

public interface IWindowDialogService
{
    public string WindowTitle { get; set; }
    public object DataContext { get; set; }
    public bool? ShowEditViewDialog();
    public Result<IEnumerable<TEntity>> ShowListViewDialog<TEntity>(ISelectItemsViewModel<TEntity> selectItemsVm) where TEntity:BaseEntity,new();
    
}
