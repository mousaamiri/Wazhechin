using Wazhechin.ViewModel.Helper;

namespace Wazhechin.ViewModel.Event;

public class NavigationItemChangedEvent:PubSubEvent<NavigationItemChangedEventArgs>
{
    
}

public class NavigationItemChangedEventArgs(Type vmType) 
{
    public Type VmType { get; set; } = vmType;
}