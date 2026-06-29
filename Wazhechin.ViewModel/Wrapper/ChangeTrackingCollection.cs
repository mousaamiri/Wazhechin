using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace Wazhechin.ViewModel.Wrapper;

/// <summary>
/// A collection that tracks changes to its items, including additions, removals, and modifications.
/// </summary>
/// <typeparam name="T">The type of the items, which must implement <see cref="IValidatableTrackingObject"/>.</typeparam>
public class ChangeTrackingCollection<T> : ObservableCollection<T>, IValidatableTrackingObject
    where T : class, IValidatableTrackingObject
{
    #region Fields

    private readonly IList<T> _initialCollection;
    private readonly ObservableCollection<T> _addedItems;
    private readonly ObservableCollection<T> _removedItems;
    private readonly ObservableCollection<T> _modifiedItems;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeTrackingCollection{T}"/> class.
    /// </summary>
    /// <param name="items">The initial items to populate the collection.</param>
    public ChangeTrackingCollection(IEnumerable<T> items) : base(items)
    {
        _initialCollection = this.ToList();
        _addedItems = new ObservableCollection<T>();
        _removedItems = new ObservableCollection<T>();
        _modifiedItems = new ObservableCollection<T>();

        AddedItems = new ReadOnlyObservableCollection<T>(_addedItems);
        RemovedItems = new ReadOnlyObservableCollection<T>(_removedItems);
        ModifiedItems = new ReadOnlyObservableCollection<T>(_modifiedItems);

        AttachItemPropertyChangedHandler(_initialCollection);
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets a read-only collection of items that have been added.
    /// </summary>
    public ReadOnlyObservableCollection<T> AddedItems { get; }

    /// <summary>
    /// Gets a read-only collection of items that have been removed.
    /// </summary>
    public ReadOnlyObservableCollection<T> RemovedItems { get; }

    /// <summary>
    /// Gets a read-only collection of items that have been modified.
    /// </summary>
    public ReadOnlyObservableCollection<T> ModifiedItems { get; }

    /// <summary>
    /// Gets a value indicating whether the collection or its items have changed.
    /// </summary>
    public bool IsChanged => _addedItems.Count > 0 || _removedItems.Count > 0 || _modifiedItems.Count > 0;

    /// <summary>
    /// Gets a value indicating whether all items in the collection are valid.
    /// </summary>
    public bool IsValid => this.All(x => x.IsValid);

    #endregion

    #region Public Methods

    /// <summary>
    /// Accepts all changes, clearing the change tracking state.
    /// </summary>
    public void AcceptChanges()
    {
        _modifiedItems.Clear();
        _addedItems.Clear();
        _removedItems.Clear();
        _initialCollection.Clear();
        foreach (var item in this)
        {
            item.AcceptChanges();
            _initialCollection.Add(item);
        }

        OnPropertyChanged(new PropertyChangedEventArgs(nameof(IsChanged)));
    }

    /// <summary>
    /// Rejects all changes, restoring the original state of the collection.
    /// </summary>
    public void RejectChanges()
    {
        foreach (var item in _modifiedItems.ToList())
        {
            item.RejectChanges();
        }

        foreach (var item in _addedItems.ToList())
        {
            Remove(item);
        }

        foreach (var item in _removedItems.ToList())
        {
            item.RejectChanges(); // In case it was modified before removal
            Add(item);
        }

        OnPropertyChanged(new PropertyChangedEventArgs(nameof(IsChanged)));
    }

    #endregion

    #region Protected Methods

    /// <summary>
    /// Handles changes to the collection, updating the added, removed, and modified items.
    /// </summary>
    /// <param name="e">The event arguments for the collection change.</param>
    protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
    {
        var added = this.Where(current => !_initialCollection.Contains(current)).ToList();
        var removed = _initialCollection.Where(current => !this.Contains(current)).ToList();
        var modified = this.Except(added).Except(removed).Where(x => x.IsChanged).ToList();

        UpdateObservableCollection(_addedItems, added);
        UpdateObservableCollection(_removedItems, removed);
        UpdateObservableCollection(_modifiedItems, modified);
        if (e.OldItems != null)
        {
            DetachItemPropertyChangedHandler(e.OldItems.Cast<T>());
        }

        if (e.NewItems != null)
        {
            AttachItemPropertyChangedHandler(e.NewItems.Cast<T>());
        }

        OnPropertyChanged(new PropertyChangedEventArgs(nameof(IsChanged)));
        base.OnCollectionChanged(e);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Attaches the PropertyChanged event handler to the specified items.
    /// </summary>
    /// <param name="items">The items to attach the handler to.</param>
    private void AttachItemPropertyChangedHandler(IEnumerable<T> items)
    {
        foreach (var item in items)
        {
            item.PropertyChanged += ItemOnPropertyChanged;
        }
    }

    /// <summary>
    /// Detaches the PropertyChanged event handler from the specified items.
    /// </summary>
    /// <param name="items">The items to detach the handler from.</param>
    private void DetachItemPropertyChangedHandler(IEnumerable<T> items)
    {
        foreach (var item in items)
        {
            item.PropertyChanged -= ItemOnPropertyChanged;
        }
    }

    /// <summary>
    /// Handles PropertyChanged events for items in the collection.
    /// </summary>
    /// <param name="sender">The sender of the event.</param>
    /// <param name="e">The event arguments.</param>
    private void ItemOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not T item) return;

        if (_addedItems.Contains(item)) return;

        if (item.IsChanged)
        {
            if (!_modifiedItems.Contains(item))
                _modifiedItems.Add(item);
        }
        else
        {
            _modifiedItems.Remove(item);
        }

        OnPropertyChanged(new PropertyChangedEventArgs(nameof(IsChanged)));
    }

    /// <summary>
    /// Updates the specified observable collection with the provided items.
    /// </summary>
    /// <param name="collection">The observable collection to update.</param>
    /// <param name="items">The items to populate the collection with.</param>
    private void UpdateObservableCollection(ObservableCollection<T> collection, List<T> items)
    {
        collection.Clear();
        foreach (var item in items)
        {
            collection.Add(item);
        }
    }

    #endregion
}