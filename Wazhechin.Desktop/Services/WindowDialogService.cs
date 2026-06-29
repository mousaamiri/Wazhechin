using MahApps.Metro.Controls;
using System.Windows;
using System.Windows.Media;
using Wazhechin.Common;
using Wazhechin.Desktop.Views.Options;
using Wazhechin.Model;
using Wazhechin.Model.Base;
using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.Model;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.ViewModels.Options;

namespace Wazhechin.Desktop.Services;

public class WindowDialogService : IWindowDialogService
{
    private Window _dialogWindow;
    public string WindowTitle { get; set; }
    public object DataContext { get; set; }

    public bool? ShowEditViewDialog()
    {
        _dialogWindow = new MetroWindow
        {
            Title = WindowTitle,
            Content = DataContext,
            Width = 800,
            Height = 900,
            FontSize = 18,
            FontFamily = new FontFamily("Pinar"),
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            WindowStyle = WindowStyle.None,
            WindowState = WindowState.Normal,
            FlowDirection = FlowDirection.RightToLeft,
        };

        if (DataContext is IDetailViewModel vm)
        {
            vm.OnRequestClose -= VmOnOnRequestClose;
            vm.OnRequestClose += VmOnOnRequestClose;
            //InitializeComponents();
        }
      

        return _dialogWindow.ShowDialog();

    }

    
    public Result<IEnumerable<TEntity>> ShowListViewDialog<TEntity>(ISelectItemsViewModel<TEntity> selectItemsVm) 
        where TEntity : BaseEntity,new()
    {
        var userControl = new ChooseBooksListViewModel
        {
            DataContext = DataContext
        };
        _dialogWindow = new MetroWindow
        {
            Title = WindowTitle,
            Content = userControl,
            Width = 600,
            Height = 800,
            FontSize = 18,
            FontFamily = new FontFamily("Pinar"),
            WindowStartupLocation = WindowStartupLocation.CenterScreen,
            WindowStyle = WindowStyle.None,
            WindowState = WindowState.Normal,
            FlowDirection = FlowDirection.RightToLeft,
        };
        selectItemsVm.OnRequestToCloseSelectViewModel-=ChooseItemsVmOnOnRequestToCloseSelectViewModel;
        selectItemsVm.OnRequestToCloseSelectViewModel+=ChooseItemsVmOnOnRequestToCloseSelectViewModel;
        var dialogResult = _dialogWindow.ShowDialog();
        var list = Enumerable.Empty<TEntity>();
        
        if (dialogResult == true)
        {
            var db = DataContext as ISelectItemsViewModel<TEntity>;
            list = db?.GetSelectedItems().Select(x=>x.Entity);
            return Result<IEnumerable<TEntity>>.Success(list!,"ایتم با موفقیت انتخاب شد");
        }
        return Result<IEnumerable<TEntity>>.Failure("عملیات کنسل شد");
    }

    private void ChooseItemsVmOnOnRequestToCloseSelectViewModel(bool e)
    {
        if (_dialogWindow != null)
        {
            _dialogWindow.DialogResult = e;
            _dialogWindow.Close();
        }
    }

    private void SelectVm_OnRequestToClose(object? sender, bool e)
    {
        VmOnOnRequestClose(e);
    }


    private void VmOnOnRequestClose(bool dialogResult)
    {
        if (_dialogWindow != null)
        {
            _dialogWindow.DialogResult = dialogResult;
            _dialogWindow.Close();
        }

    }
}