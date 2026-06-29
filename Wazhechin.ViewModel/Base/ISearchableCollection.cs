using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Wazhechin.ViewModel.Base;

/// <summary>
/// Defines a contract for searchable collections.
/// </summary>
public interface ISearchableCollection<T>
{
    /// <summary>
    /// Gets the read-only collection of entities.
    /// </summary>
    ReadOnlyObservableCollection<T> Entities { get; }

    /// <summary>
    /// Loads the searchable collection with the specified items.
    /// </summary>
    /// <param name="collection">The collection of items to load.</param>
    void LoadSearchableCollection(IEnumerable<T> collection);
}

/// <summary>
/// Base class for searchable collections, providing filtering and observable collection management.
/// </summary>
public abstract class SearchableCollectionBase<T> : Observable, ISearchableCollection<T>
{
    #region Fields

    private readonly List<T> _originalCollection;
    private string _searchText;
    protected readonly ObservableCollection<T> FilteredEntities;
    protected Func<T, string, bool> FilterPredicate { get; private set; }

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="SearchableCollectionBase{T}"/> class.
    /// </summary>
    protected SearchableCollectionBase()
    {
        FilteredEntities = new ObservableCollection<T>();
        Entities = new ReadOnlyObservableCollection<T>(FilteredEntities);
        _originalCollection = new List<T>();
        FilterCommand = new DelegateCommand(OnFilter);
        SetFilter();
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the read-only observable collection of entities.
    /// </summary>
    public ReadOnlyObservableCollection<T> Entities { get; }

    /// <summary>
    /// Gets or sets the search text used for filtering entities.
    /// </summary>
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                OnFilter();
            }
        }
    }

    /// <summary>
    /// Gets the command to trigger filtering of entities.
    /// </summary>
    public ICommand FilterCommand { get; }

    #endregion

    #region Public Methods

    /// <summary>
    /// Loads the searchable collection with the specified items.
    /// </summary>
    /// <param name="collection">The collection of items to load.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="collection"/> is null.</exception>
    public void LoadSearchableCollection(IEnumerable<T> collection)
    {
        ArgumentNullException.ThrowIfNull(collection);

        _originalCollection.Clear();
        FilteredEntities.Clear();

        foreach (var item in collection)
        {
            _originalCollection.Add(item);
            FilteredEntities.Add(item);
        }
    }

    #endregion

    #region Protected Methods

    /// <summary>
    /// Sets the filter predicate for the collection. Must be implemented by derived classes.
    /// </summary>
    protected abstract void SetFilter();

    /// <summary>
    /// Sets the predicate used for filtering entities.
    /// </summary>
    /// <param name="predicate">The predicate to filter entities based on search text.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="predicate"/> is null.</exception>
    protected void SetFilterPredicate(Func<T, string, bool> predicate)
    {
        FilterPredicate = predicate ?? throw new ArgumentNullException(nameof(predicate));
    }

    /// <summary>
    /// Filters the collection based on the current search text and predicate.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="FilterPredicate"/> is not set.</exception>
    protected virtual void OnFilter()
    {
        if (FilterPredicate == null)
            throw new InvalidOperationException("Filter predicate has not been set. Call SetFilter() in constructor.");

        var filteredItems = string.IsNullOrWhiteSpace(SearchText)
            ? _originalCollection
            : _originalCollection.Where(item => FilterPredicate(item, SearchText));

        FilteredEntities.Clear();
        foreach (var item in filteredItems)
        {
            FilteredEntities.Add(item);
        }
    }

    #endregion
}