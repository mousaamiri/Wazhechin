using System.Windows.Input;
using Wazhechin.Model.Base;
using Wazhechin.Service.Base;
using Wazhechin.ViewModel.Helper;
using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.Service;

namespace Wazhechin.ViewModel.Base;

/// <summary>
/// Base class for list ViewModels, managing searchable collections and related commands.
/// </summary>
public abstract class ListViewModelBase<TEntity> : SearchableCollectionBase<TEntity>, IListViewModel
    where TEntity : BaseEntity, new()
{
    #region Fields
    private readonly IDetailViewModelFactory _detailViewModelFactory;
    private readonly IWindowDialogService _winService;
    private readonly string _detailViewModelName;
    protected readonly IServiceBase<TEntity> Service;
    protected readonly IMessageService MsgService;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="ListViewModelBase{TEntity}"/> class.
    /// </summary>
    /// <param name="detailViewModelFactory">Factory for creating detail ViewModels.</param>
    /// <param name="winService">Service for handling window dialogs.</param>
    /// <param name="service">Service for entity operations.</param>
    /// <param name="msgService">Service for displaying messages.</param>
    /// <param name="detailViewModelName">Name of the detail ViewModel.</param>
    protected ListViewModelBase(
        IDetailViewModelFactory detailViewModelFactory,
        IWindowDialogService winService,
        IMessageService msgService,
        IServiceBase<TEntity> service,
        string detailViewModelName)
    {
        _detailViewModelFactory = detailViewModelFactory;
        _winService = winService;
        Service = service;
        MsgService = msgService;
        _detailViewModelName = detailViewModelName;

        EditCommand = new AsyncDelegateCommand<object>(EditCommandExecuted);
        AddCommand = new AsyncDelegateCommand(AddCommandExecuted);
        ViewCommand = new AsyncDelegateCommand<object>(ViewCommandExecuted);
        DeleteCommand = new AsyncDelegateCommand<object>(DeleteCommandExecuted);
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the command to edit an entity.
    /// </summary>
    public ICommand EditCommand { get; private set; }

    /// <summary>
    /// Gets the command to view an entity.
    /// </summary>
    public ICommand ViewCommand { get; private set; }

    /// <summary>
    /// Gets the command to add a new entity.
    /// </summary>
    public ICommand AddCommand { get; private set; }

    /// <summary>
    /// Gets the command to delete an entity.
    /// </summary>
    public ICommand DeleteCommand { get; private set; }
    #endregion

    #region Public Methods
    /// <summary>
    /// Loads the collection of entities asynchronously.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task LoadAsync()
    {
        var entities = await Service.GetAllAsync();
        LoadSearchableCollection(entities);
    }
    #endregion

    #region Protected Methods
    /// <summary>
    /// Executes the delete command for a specific entity.
    /// </summary>
    /// <param name="entityId">The ID of the entity to delete.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    protected virtual async Task DeleteCommandExecuted(object entityId)
    {
        if (entityId is not int id) return;
        var result =await MsgService.ShowWarning("آیا مطمئن هستید می‌خواهید این آیتم را حذف کنید؟", "حذف آیتم");
        if (result == MessageDialogResult.Yes)
        {
            var response = await Service.DeleteAsync(id);
            if (response.IsSuccess)
                await LoadAsync();
            else
                await MsgService.ShowError(response.Message, "خطا در حذف آیتم");
        }
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Executes the edit command for a specific entity.
    /// </summary>
    /// <param name="entityId">The ID of the entity to edit.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task EditCommandExecuted(object entityId)
    {
        if (entityId is int id)
            await OpenEditViewModel(id, _detailViewModelName,true);
    }

    /// <summary>
    /// Executes the add command to create a new entity.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task AddCommandExecuted()
    {
        await OpenEditViewModel(0, _detailViewModelName,true);
    }

    /// <summary>
    /// Executes the view command to display an entity.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task ViewCommandExecuted(object obj)
    {
        if(obj is int id)
            await OpenEditViewModel(id, _detailViewModelName);
    }

    /// <summary>
    /// Opens the edit ViewModel for an entity.
    /// </summary>
    /// <param name="id">The ID of the entity to edit (0 for new entities).</param>
    /// <param name="detailViewModelName">The name of the detail ViewModel.</param>
    /// <param name="isEditMode">Set Edit/View mode.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task OpenEditViewModel(int id, string detailViewModelName,bool? isEditMode=null)
    {
        var vm = _detailViewModelFactory.Create(detailViewModelName);
        await vm.LoadAsync(id,isEditMode);
        _winService.DataContext = vm;
        _winService.WindowTitle = isEditMode!=false? "ویرایش آیتم":"نمایش آیتم";
        var result = _winService.ShowEditViewDialog();
        if (result == true)
            await LoadAsync();
    }
    #endregion
}