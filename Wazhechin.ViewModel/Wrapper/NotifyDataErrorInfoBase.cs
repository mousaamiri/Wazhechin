using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Wazhechin.ViewModel.Base;

namespace Wazhechin.ViewModel.Wrapper;

public class NotifyDataErrorInfoBase : Observable, INotifyDataErrorInfo
{
    protected readonly Dictionary<string, List<string>> Errors = new Dictionary<string, List<string>>();
    public IEnumerable GetErrors(string? propertyName)
    {
        if (string.IsNullOrEmpty(propertyName) || !Errors.TryGetValue(propertyName, out var value))
            return Enumerable.Empty<string>();
        return value;
    }

    protected void ClearErrors()
    {
        foreach (var propertyName in Errors.Keys.Cast<string>().ToList())
        {
            Errors.Remove(propertyName);
            OnErrorChanged(propertyName);
        }
    }
    protected void ClearErrors(string? propertyName)
    {
        if (propertyName == null)
        {
            ClearErrors();
            return;
        }

        if (!Errors.ContainsKey(propertyName)) return;
        Errors.Remove(propertyName);

    }
    public bool HasErrors => Errors.Any();
    protected void AddError(string propertyName, string errorMessage)
    {
        if (string.IsNullOrEmpty(propertyName) || string.IsNullOrEmpty(errorMessage)) return;
        if (!Errors.ContainsKey(propertyName))
        {
            Errors[propertyName] = new List<string>();
        }
        if (!Errors[propertyName].Contains(errorMessage))
        {
            Errors[propertyName].Add(errorMessage);
            OnErrorChanged(propertyName);
        }
    }
    public void OnErrorChanged(string propertyName)
        => ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;
}