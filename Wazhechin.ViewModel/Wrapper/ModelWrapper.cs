using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Wazhechin.ViewModel.Wrapper;

/// <summary>
/// A wrapper class for models that supports change tracking and validation.
/// </summary>
public class ModelWrapper<T> : NotifyDataErrorInfoBase, IValidatableTrackingObject, IValidatableObject
{
    #region Fields
    private readonly T _model;
    private readonly Dictionary<string, object> _originalValues;
    private readonly List<IValidatableTrackingObject> _trackedObjects;
    #endregion

    #region Constructors
    /// <summary>
    /// Initializes a new instance of the <see cref="ModelWrapper{T}"/> class.
    /// </summary>
    /// <param name="model">The model to wrap.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="model"/> is null.</exception>
    public ModelWrapper(T model)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model), "The model cannot be null.");
        _originalValues = new Dictionary<string, object>();
        _trackedObjects = new List<IValidatableTrackingObject>();

        InitializeComplexProperties(model);
        InitializeCollectionProperties(model);
        Validate();
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the underlying model.
    /// </summary>
    public T Model => _model;

    /// <summary>
    /// Gets a value indicating whether the model or its tracked objects have changed.
    /// </summary>
    public bool IsChanged => _originalValues.Count > 0 || _trackedObjects.Any(x => x.IsChanged);

    /// <summary>
    /// Gets a value indicating whether the model and its tracked objects are valid.
    /// </summary>
    public bool IsValid => !HasErrors && _trackedObjects.All(x => x.IsValid);
    #endregion

    #region Public Methods
    /// <summary>
    /// Accepts all changes, clearing the change tracking state.
    /// </summary>
    public void AcceptChanges()
    {
        _originalValues.Clear();
        foreach (var trackingObject in _trackedObjects)
        {
            trackingObject.AcceptChanges();
        }

        OnPropertyChanged(string.Empty);
    }

    /// <summary>
    /// Rejects all changes, restoring original values.
    /// </summary>
    public void RejectChanges()
    {
        foreach (var propertyName in _originalValues.Keys.ToList())
        {
            typeof(T).GetProperty(propertyName)?.SetValue(_model, GetOriginalValue<object>(propertyName));
        }

        _originalValues.Clear();

        foreach (var trackingObject in _trackedObjects)
        {
            trackingObject.RejectChanges();
        }

        Validate();
        OnPropertyChanged(string.Empty);
    }

    /// <summary>
    /// Gets the original value of a property before it was changed.
    /// </summary>
    /// <typeparam name="TValue">The type of the property value.</typeparam>
    /// <param name="propertyName">The name of the property.</param>
    /// <returns>The original value of the property, or the current value if unchanged.</returns>
    public TValue GetOriginalValue<TValue>(string propertyName)
    {
        return _originalValues.TryGetValue(propertyName, out var value)
            ? (TValue)value
            : GetValue<TValue>(propertyName);
    }

    /// <summary>
    /// Determines whether a property has been changed.
    /// </summary>
    /// <param name="propertyName">The name of the property.</param>
    /// <returns>True if the property has changed; otherwise, false.</returns>
    public bool GetIsChanged(string propertyName) => _originalValues.ContainsKey(propertyName);
    #endregion

    #region Protected Methods
    /// <summary>
    /// Initializes complex properties for change tracking. Should be implemented by derived classes.
    /// </summary>
    /// <param name="model">The model to initialize properties for.</param>
    protected virtual void InitializeComplexProperties(T model)
    {
    }

    /// <summary>
    /// Initializes collection properties for change tracking. Should be implemented by derived classes.
    /// </summary>
    /// <param name="model">The model to initialize properties for.</param>
    protected virtual void InitializeCollectionProperties(T model)
    {
    }

    /// <summary>
    /// Registers a complex property for change tracking.
    /// </param name="model">The complex property model to track.</param>
    protected void RegisterComplexProperties<TModel>(TModel model)
        where TModel : IValidatableTrackingObject
    {
        RegisterChangeTrackingObject(model);
    }

    /// <summary>
    /// Registers a collection property for change tracking.
    /// </summary>
    /// <typeparam name="TWrapper">The type of the wrapper for the collection items.</typeparam>
    /// <typeparam name="TModel">The type of the model for the collection items.</typeparam>
    /// <param name="wrapperCollection">The wrapper collection to track.</param>
    /// <param name="modelCollection">The underlying model collection.</param>
    protected void RegisterCollectionProperties<TWrapper, TModel>(
        ChangeTrackingCollection<TWrapper> wrapperCollection,
        List<TModel> modelCollection)
        where TWrapper : ModelWrapper<TModel>
    {
        wrapperCollection.CollectionChanged += (sender, args) =>
        {
            modelCollection.Clear();
            modelCollection.AddRange(wrapperCollection.Select(w => w.Model));
            Validate();
        };
        RegisterChangeTrackingObject(wrapperCollection);
    }

    /// <summary>
    /// Sets the value of a property and tracks changes.
    /// </summary>
    /// <typeparam name="TValue">The type of the property value.</typeparam>
    /// <param name="newValue">The new value to set.</param>
    /// <param name="propertyName">The name of the property.</param>
    protected virtual void SetValue<TValue>(TValue newValue, [CallerMemberName] string propertyName = null)
    {
        var property = typeof(T).GetProperty(propertyName);
        if (property == null) return;

        var currentValue = (TValue?)property.GetValue(_model);
        if (Equals(currentValue, newValue)) return;

        UpdateOriginalValue(propertyName, currentValue, newValue);
        property.SetValue(_model, newValue);
        Validate();
        OnPropertyChanged(propertyName);
        OnPropertyChanged($"{propertyName}IsChanged");
    }

    /// <summary>
    /// Gets the value of a property.
    /// </summary>
    /// <typeparam name="TValue">The type of the property value.</typeparam>
    /// <param name="propertyName">The name of the property.</param>
    /// <returns>The value of the property.</returns>
    /// <exception cref="ArgumentException">Thrown when the property does not exist.</exception>
    protected virtual TValue GetValue<TValue>([CallerMemberName] string propertyName = null)
    {
        var property = typeof(T).GetProperty(propertyName)
            ?? throw new ArgumentException($"Property {propertyName} does not exist on type {typeof(T).Name}");

        var value = property.GetValue(_model);
        return value == null ? default : (TValue)value;
    }

    /// <summary>
    /// Updates the original value of a property for change tracking.
    /// </summary>
    /// <typeparam name="TValue">The type of the property value.</typeparam>
    /// <param name="propertyName">The name of the property.</param>
    /// <param name="currentValue">The current value of the property.</param>
    /// <param name="newValue">The new value of the property.</param>
    protected virtual void UpdateOriginalValue<TValue>(string propertyName, TValue currentValue, TValue newValue)
    {
        if (!_originalValues.ContainsKey(propertyName))
        {
            _originalValues[propertyName] = currentValue!;
            OnPropertyChanged(nameof(IsChanged));
        }
        else if (Equals(newValue, _originalValues[propertyName]))
        {
            _originalValues.Remove(propertyName);
            OnPropertyChanged(nameof(IsChanged));
        }
    }

    /// <summary>
    /// Validates the model and updates error information.
    /// </summary>
    protected virtual void Validate()
    {
        var result = new List<ValidationResult>();
        var validationContext = new ValidationContext(this);
        Validator.TryValidateObject(this, validationContext, result, true);
        var propertyNames = result.SelectMany(r => r.MemberNames).Distinct().ToList();
        ClearErrors();
        foreach (var propertyName in propertyNames)
        {
            Errors[propertyName] = result
                .Where(r => r.MemberNames.Contains(propertyName))
                .Select(r => r.ErrorMessage)
                .Distinct()
                .ToList();
            OnErrorChanged(propertyName);
        }
        OnPropertyChanged(nameof(IsValid));
    }
    #endregion

    #region Private Methods
    /// <summary>
    /// Registers an object for change tracking and subscribes to its PropertyChanged event.
    /// </summary>
    /// <typeparam name="TModel">The type of the tracked object.</typeparam>
    /// <param name="model">The object to track.</param>
    private void RegisterChangeTrackingObject<TModel>(TModel model)
        where TModel : IValidatableTrackingObject
    {
        if (!_trackedObjects.Contains(model))
        {
            _trackedObjects.Add(model);
            model.PropertyChanged += TrackingObjectPropertyChanged;
        }
    }

    /// <summary>
    /// Handles PropertyChanged events for tracked objects.
    /// </summary>
    /// <param name="sender">The sender of the event.</param>
    /// <param name="e">The event arguments.</param>
    private void TrackingObjectPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(IsChanged))
            OnPropertyChanged(nameof(IsChanged));
        if (e.PropertyName == nameof(IsValid))
            OnPropertyChanged(nameof(IsValid));
    }
    #endregion

    #region IValidatableObject Implementation
    /// <summary>
    /// Validates the object according to the validation context.
    /// </summary>
    /// <param name="validationContext">The validation context.</param>
    /// <returns>An enumerable of validation results.</returns>
    public virtual IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        yield break;
    }
    #endregion
}