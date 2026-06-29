using System.Windows.Input;
using Wazhechin.Model.Base;
using Wazhechin.Service.Base;
using Wazhechin.ViewModel.Interfaces;
using Wazhechin.ViewModel.Service;
using Wazhechin.ViewModel.Wrapper;

namespace Wazhechin.ViewModel.Base;

/// <summary>
/// Base class for detail ViewModels, providing functionality for managing and saving entities.
/// </summary>
/// <typeparam name="TEntity">The type of the entity, which must inherit from <see cref="BaseEntity"/>.</typeparam>
/// <typeparam name="TWrapper">The type of the wrapper, which must inherit from <see cref="ModelWrapper{TEntity}"/>.</typeparam>
public abstract class DetailViewModelBase<TEntity, TWrapper> : Observable, IDetailViewModel
    where TEntity : BaseEntity, new()
    where TWrapper : ModelWrapper<TEntity>
{
    #region Fields
    private TWrapper? _modelWrapper;
    protected readonly IServiceBase<TEntity> Service;
    protected readonly IMessageService MsgService;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="DetailViewModelBase{TEntity, TWrapper}"/> class.
    /// </summary>
    /// <param name="service">The service for entity operations.</param>
    /// <param name="msgService">The service for displaying messages.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="service"/> or <paramref name="msgService"/> is null.</exception>
    protected DetailViewModelBase(IServiceBase<TEntity> service, IMessageService msgService)
    {
        Service = service ?? throw new ArgumentNullException(nameof(service));
        MsgService = msgService ?? throw new ArgumentNullException(nameof(msgService));

        SaveCommand = new AsyncDelegateCommand(SaveCommandExecuted, SaveCommandCanExecute);
        CancelCommand = new DelegateCommand(CancelCommandExecuted);
        ResetCommand = new DelegateCommand(ResetExecuted, ResetCanExecute);
        SelectItemCommand = new AsyncDelegateCommand(AddSelectedItems, CanSelectItem);
        ReturnCommand = new DelegateCommand<object>(ReturnItem);

    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets a value indicating whether the ViewModel is in edit mode. Null indicates edit mode by default.
    /// </summary>
    public bool? IsInEditMode { get; set; }
    
    /// <summary>
    /// Gets the command to save changes to the entity.
    /// </summary>
    public ICommand SaveCommand { get; private set; }

    /// <summary>
    /// Gets the command to cancel changes and close the ViewModel.
    /// </summary>
    public ICommand CancelCommand { get; private set; }

    /// <summary>
    /// Gets the command to reset changes to the entity.
    /// </summary>
    public ICommand ResetCommand { get; private set; }
    /// <summary>
    /// Gets the command to add an Item to DataGrid ItemsSource.
    /// </summary>
    public ICommand SelectItemCommand { get; private set; }
    /// <summary>
    /// Gets or sets the command to remove an Item from DataGrid ItemSource.
    /// </summary>
    public ICommand ReturnCommand { get; private set; }

    /// <summary>
    /// Gets or sets the wrapper for the entity model.
    /// </summary>
    public TWrapper Wrapper
    {
        get => _modelWrapper ?? throw new InvalidOperationException("مدل رپر مقداردهی اولیه نشده است.");
        set
        {
            if (_modelWrapper != null)
            {
                _modelWrapper.PropertyChanged -= WrapperPropertyChanged;
            }
            if (SetProperty(ref _modelWrapper, value))
            {
                if (_modelWrapper != null)
                {
                    _modelWrapper.PropertyChanged += WrapperPropertyChanged;
                }
                InvalidateCommands();
            }
        }
    }
    #endregion

    #region Events
    /// <summary>
    /// Occurs when the ViewModel requests to be closed.
    /// </summary>
    public event Action<bool>? OnRequestClose;
    #endregion

    #region Public Methods
    /// <summary>
    /// Loads the entity asynchronously based on the specified ID.
    /// </summary>
    /// <param name="id">The ID of the entity to load. Use 0 to create a new entity.</param>
    /// /// <param name="isEditMode">Indicates whether to load the entity in edit mode. Null indicates edit mode by default.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    
    public virtual async Task LoadAsync(int id,bool? isEditMode=null)
    {
        TEntity? model = id == 0
            ? CreateNewEntity()
            : await Service.GetByIdAsync(id);

        if (model == null)
        {
            MsgService.ShowError("موجودیت مورد نظر یافت نشد.", "خطا در بارگذاری");
            return;
        }

        var newWrapper = (TWrapper)Activator.CreateInstance(typeof(TWrapper), model)!;
        Wrapper = newWrapper;
        IsInEditMode = isEditMode;
        OnPropertyChanged(nameof(IsInEditMode)); // Notify UI of mode change
        Wrapper.AcceptChanges(); //TODO: this line maybe made problem //
        InvalidateCommands();
    }
    

    #endregion

    #region Protected Methods
    /// <summary>
    /// Creates and returns a new instance of the entity type <typeparamref name="TEntity"/>.
    /// This method is used when a fresh instance is required for creation or initialization purposes.
    /// </summary>
    /// <returns>A new instance of <typeparamref name="TEntity"/>.</returns>
    protected abstract TEntity CreateNewEntity();

    /// <summary>
    /// Determines whether the save command can be executed.
    /// </summary>
    /// <returns>True if the wrapper has changed and is valid; otherwise, false.</returns>
    protected virtual bool SaveCommandCanExecute() =>IsInEditMode is null or true && _modelWrapper?.IsChanged == true && _modelWrapper?.IsValid == true;

    /// <summary>
    /// Executes the save command to persist changes to the entity.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    protected virtual async Task SaveCommandExecuted()
    {
        var result = await Service.SaveChangesAsync(Wrapper.Model);
        if (result.IsSuccess)
        {
            Wrapper.AcceptChanges();
            MsgService.ShowSuccess("تغییرات با موفقیت ذخیره شدند","پیام موفقیت");
            RaiseRequestClose(true);
        }
        else
        {
            MsgService.ShowError(result.Message, "(دیتابیس) خطای کنسل/ذخیره");
        }
    }

    /// <summary>
    /// Executes the cancel command to reject changes and request closure.
    /// </summary>
    protected virtual void CancelCommandExecuted()
    {
        Wrapper.RejectChanges();
        RaiseRequestClose(true);
    }

    /// <summary>
    /// Determines whether the reset command can be executed.
    /// </summary>
    /// <returns>True if the reset command can be executed; otherwise, false.</returns>
    protected virtual bool ResetCanExecute()
    {
        return IsInEditMode is null or true &&_modelWrapper?.IsChanged == true; // Updated logic to allow reset when changed
    }
    
    /// <summary>
    /// Executes the reset command to revert changes to the entity.
    /// </summary>
    protected virtual void ResetExecuted()
    {
        Wrapper.RejectChanges();
        InvalidateCommands();
    }
    /// <summary>
    /// Determines whether an item can be selected.
    /// </summary>
    /// <returns>True if the item is selectable; otherwise, false.</returns>
    protected virtual bool CanSelectItem()
    {
        return false;
    }
    /// <summary>
    /// Opens a dialog to select Items and adds the selected Items to the DataGrid ItemSource.
    /// </summary>
    protected virtual Task AddSelectedItems()
    {
        return Task.CompletedTask;
    }
    /// <summary>
    /// Executes the ReturnBook command to remove an item from the collection of DataGrid.
    /// </summary>
    /// <param name="obj"></param>
    /// <summary>
    /// The item from DataGrid.
    /// </summary>
    protected virtual void ReturnItem(object? obj)
    {
        
    }
    /// <summary>
    /// Raises the <see cref="OnRequestClose"/> event to request closure of the ViewModel.
    /// </summary>
    /// <param name="result">The result indicating whether the operation was successful.</param>
    protected void RaiseRequestClose(bool result) => OnRequestClose?.Invoke(result);

    /// <summary>
    /// Invalidates the state of all commands to update their CanExecute status.
    /// </summary>
    protected void InvalidateCommands()
    {
        ((AsyncDelegateCommand)SaveCommand).RaiseCanExecuteChanged();
        ((DelegateCommand)ResetCommand).RaiseCanExecuteChanged();
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Handles PropertyChanged events for the wrapper.
    /// </summary>
    /// <param name="sender">The sender of the event.</param>
    /// <param name="e">The event arguments.</param>
    private void WrapperPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        InvalidateCommands();
    }
    #endregion
}