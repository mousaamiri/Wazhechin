using System.ComponentModel;

namespace Wazhechin.ViewModelTests.Extensions;

public static class NotifyPropertyChangedExtensions
{
    public static bool IsPropertyChangedFired(this INotifyPropertyChanged propertyChanged,Action action, string propertyName)
    {
        var fired = false;
        propertyChanged.PropertyChanged += (sender, args) =>
        {
            if (args.PropertyName == propertyName)
            {
                fired = true;
            }
        };
        action?.Invoke();
        return fired;
    }
}