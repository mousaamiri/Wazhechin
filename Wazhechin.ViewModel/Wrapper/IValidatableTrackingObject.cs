using System.ComponentModel;

namespace Wazhechin.ViewModel.Wrapper;

public interface IValidatableTrackingObject:IRevertibleChangeTracking,INotifyPropertyChanged
{
    bool IsValid { get; }
}