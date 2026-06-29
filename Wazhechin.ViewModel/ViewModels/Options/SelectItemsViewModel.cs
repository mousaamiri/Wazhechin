using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using Wazhechin.Model.Base;
using Wazhechin.Service.Base;
using Wazhechin.ViewModel.Base;
using Wazhechin.ViewModel.Model;
using Wazhechin.ViewModel.Service;

namespace Wazhechin.ViewModel.ViewModels.Options
{
    /// <summary>
    /// ViewModel for selecting items of type TEntity with search and limit functionality.
    /// </summary>
    /// <typeparam name="TEntity">The entity type, must inherit from BaseEntity.</typeparam>
    public class SelectItemsViewModel<TEntity> : SearchableCollectionBase<SelectableItem<TEntity>>,
        ISelectItemsViewModel<TEntity>
        where TEntity : BaseEntity, new()
    {
        #region Fields
        private readonly IServiceBase<TEntity> _service;
        private readonly IMessageService _msgService;
        #endregion

        #region Properties
        /// <summary>
        /// Gets the warning text for the selection limit.
        /// </summary>
        public string LimitWarningText => $"شما تنها مجاز به انتخاب {Limit?.ToString() ?? "---"} کتاب هستید";

        /// <summary>
        /// Gets the text describing the currently selected items.
        /// </summary>
        public string SelectedItemsText => GetSelectedBooksText();

        /// <summary>
        /// Gets or sets the maximum number of items that can be selected.
        /// </summary>
        public int? Limit { get; set; }

        /// <summary>
        /// Gets or sets the reserved item IDs.
        /// </summary>
        public IEnumerable<int> ReservedItemIds { get; set; } = [];

        /// <summary>
        /// Collection of selected items.
        /// </summary>
        public readonly ObservableCollection<SelectableItem<TEntity>> SelectedItems;
        #endregion

        #region Events
        /// <summary>
        /// Event triggered when the ViewModel requests to close and return selected items.
        /// </summary>
        public event Action<bool>? OnRequestToCloseSelectViewModel;
        #endregion

        #region Commands
        /// <summary>
        /// Command to cancel the selection and close the ViewModel.
        /// </summary>
        public ICommand CancelCommand { get; }

        /// <summary>
        /// Command to save the selected items and close the ViewModel.
        /// </summary>
        public ICommand SaveAndReturnCommand { get; }

        /// <summary>
        /// Command to add or remove an item from the selected items list.
        /// </summary>
        public ICommand AddToListCommand { get; }
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the ChooseItemsViewModel.
        /// </summary>
        /// <param name="service">The service to retrieve items.</param>
        /// <param name="msgService">The message service for displaying errors.</param>
        public SelectItemsViewModel(IServiceBase<TEntity> service, IMessageService msgService)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _msgService = msgService;

            SelectedItems = [];

            CancelCommand = new DelegateCommand(OnCancel);
            SaveAndReturnCommand = new DelegateCommand(OnSaveAndReturn);
            AddToListCommand = new DelegateCommand<object>(OnAddToList, OnCanAddToList);
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Loads the items asynchronously and populates the searchable collection.
        /// </summary>
        /// <param name="displayMemberName">The name of the property to display for each item.</param>
        public async Task LoadAsync(string displayMemberName)
        {
            var list = await _service.GetAllAsync();
            LoadSearchableCollection(list.Select(x => new SelectableItem<TEntity>(x, displayMemberName)));
            SetReservedBooks(FilteredEntities, ReservedItemIds);
        }

        /// <summary>
        /// Retrieves the currently selected items.
        /// </summary>
        /// <returns>A collection of selected items.</returns>
        public IEnumerable<SelectableItem<TEntity>> GetSelectedItems()
            => SelectedItems.ToList();
        #endregion

        #region Private Methods
        /// <summary>
        /// Generates the text describing the selected items.
        /// </summary>
        /// <returns>A string representing the selected items.</returns>
        private string GetSelectedBooksText()
        {
            if (SelectedItems.Count == 0)
                return "هنوز آیتمی انتخاب نشده است";

            const int maxDisplayCount = 3;
            var displayBooks = SelectedItems.Take(maxDisplayCount);
            var sb = new StringBuilder();

            foreach (var entity in displayBooks)
            {
                if (sb.Length > 0)
                    sb.Append("، ");
                sb.Append($"[{entity.GetDisplayMember()}]");
            }

            if (SelectedItems.Count > maxDisplayCount)
                sb.Append($" و {SelectedItems.Count - maxDisplayCount} آیتم دیگر");

            return $"آیتم های انتخاب شده: {sb}";
        }

        /// <summary>
        /// Sets the reserved items in the filtered entities list based on reserved IDs.
        /// </summary>
        /// <param name="filterableEntitiesList">The list of filterable entities.</param>
        /// <param name="reservedBookIds">The IDs of reserved items.</param>
        private void SetReservedBooks(ObservableCollection<SelectableItem<TEntity>> filterableEntitiesList, IEnumerable<int> reservedBookIds)
        {
            if (filterableEntitiesList == null) throw new ArgumentNullException(nameof(filterableEntitiesList));
            if (reservedBookIds == null) throw new ArgumentNullException(nameof(reservedBookIds));

            var reservedBooksList = reservedBookIds.ToList();
            var booksLookup = filterableEntitiesList.ToDictionary(b => b.Entity.Id);
            SelectedItems.Clear();
            foreach (var reservedBookId in reservedBooksList)
            {
                if (booksLookup.TryGetValue(reservedBookId, out var selectable))
                {
                    SelectedItems.Add(selectable);
                    selectable.IsSelected = true;
                }
            }
        }

        /// <summary>
        /// Determines if an item can be added to the selected items list.
        /// </summary>
        /// <param name="arg">The item to check.</param>
        /// <returns>True if the item can be added; otherwise, false.</returns>
        private bool OnCanAddToList(object arg)
        {
            var item = arg as SelectableItem<TEntity>;
            if (Limit.HasValue)
            {
                if (item != null && item.IsSelected == true)
                    return true;
                return SelectedItems.Count < Limit.Value;
            }

            return true;
        }

        /// <summary>
        /// Handles adding or removing an item from the selected items list.
        /// </summary>
        /// <param name="obj">The item to add or remove.</param>
        private void OnAddToList(object obj)
        {
            if (obj is not SelectableItem<TEntity> selectable) return;
            var isTryingToSelect = !selectable.IsSelected;
            if (isTryingToSelect && Limit.HasValue && SelectedItems.Count >= Limit.Value)
            {
                _msgService.ShowError($"شما تنها مجاز به انتخاب {Limit.Value} کتاب هستید.", "محدودیت انتخاب");
                return;
            }

            AddOrRemoveSelectedItem(selectable);
        }

        /// <summary>
        /// Adds or removes an item from the selected items list and updates its selection state.
        /// </summary>
        /// <param name="selectable">The item to add or remove.</param>
        private void AddOrRemoveSelectedItem(SelectableItem<TEntity> selectable)
        {
            selectable.IsSelected = !selectable.IsSelected;
            if (selectable.IsSelected)
            {
                if (!SelectedItems.Contains(selectable))
                {
                    SelectedItems.Add(selectable);
                    ((DelegateCommand<object>)AddToListCommand).RaiseCanExecuteChanged();
                }
            }
            else
            {
                SelectedItems.Remove(selectable);
                ((DelegateCommand<object>)AddToListCommand).RaiseCanExecuteChanged();
            }
            OnPropertyChanged(nameof(SelectedItemsText));
        }

        /// <summary>
        /// Saves the selected items and raises the close event.
        /// </summary>
        private void OnSaveAndReturn()
            => RaiseRequestToCloseSelectViewModel(true);

        /// <summary>
        /// Clears the selected items and raises the close event.
        /// </summary>
        private void OnCancel()
        {
            RaiseRequestToCloseSelectViewModel();
        }

        /// <summary>
        /// Raises the event to close the ViewModel and return the selected items.
        /// </summary>
        private void RaiseRequestToCloseSelectViewModel(bool result=false)
            => OnRequestToCloseSelectViewModel?.Invoke(result);
        #endregion

        #region Protected Methods
        /// <summary>
        /// Updates the selection state of filtered entities during filtering.
        /// </summary>
        protected override void OnFilter()
        {
            base.OnFilter();
            foreach (var selectableItem in FilteredEntities.ToList())
            {
                selectableItem.IsSelected = SelectedItems.Contains(selectableItem);
            }
        }

        /// <summary>
        /// Sets the filter predicate for searching items based on their display member.
        /// </summary>
        protected override void SetFilter()
        {
            SetFilterPredicate((book, searchText) => book.DisplayMember!.ToString()!.Contains(searchText));
        }
        #endregion
    }
}