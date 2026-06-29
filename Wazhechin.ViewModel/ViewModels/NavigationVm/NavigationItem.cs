using Wazhechin.ViewModel.Base.Constants;

namespace Wazhechin.ViewModel.ViewModels.NavigationVm;

public class NavigationItem(string name, Symbol symbol, Type targetType)
{
    public string Name { get; set; } = name;
    public Symbol Symbol { get; set; } = symbol;
    public Type TargetType { get; set; } = targetType;
}