using Wazhechin.Model.Base;
using Wazhechin.ViewModel.Model;

namespace Wazhechin.ViewModel.ViewModels.Options;

/// <summary>
/// Interface for a ViewModel that handles selecting items of type TEntity.
/// </summary>
/// <typeparam name="TEntity">The entity type, must inherit from BaseEntity.</typeparam>
public interface ISelectItemsViewModel<TEntity> where TEntity : BaseEntity, new()
{
    #region Properties
    /// <summary>
    /// Gets or sets the maximum number of items that can be selected.
    /// </summary>
    int? Limit { get; set; }

    /// <summary>
    /// Gets or sets the reserved item IDs.
    /// </summary>
    IEnumerable<int> ReservedItemIds { get; set; }
    #endregion

    #region Events
    /// <summary>
    /// Event triggered when the ViewModel requests to close and return selected items.
    /// </summary>
    event Action<bool>? OnRequestToCloseSelectViewModel;
    #endregion

    #region Methods
    /// <summary>
    /// Loads the items asynchronously based on the specified display member name.
    /// </summary>
    /// <param name="displayMemberName">The name of the property to display for each item.</param>
    Task LoadAsync(string displayMemberName);

    /// <summary>
    /// Retrieves the currently selected items.
    /// </summary>
    /// <returns>A collection of selected items.</returns>
    IEnumerable<SelectableItem<TEntity>> GetSelectedItems();
    #endregion
}