using System.Windows;
using MahApps.Metro.IconPacks;

namespace Wazhechin.Desktop.Behaviors;

public class ButtonBehavior
{
    public static readonly DependencyProperty IconProperty;
    static ButtonBehavior()
    {
        IconProperty =DependencyProperty.RegisterAttached("Icon", typeof(PackIconFontAwesomeKind), typeof(ButtonBehavior), new PropertyMetadata(null)); 
    }
    
    public static PackIconFontAwesomeKind GetIcon(DependencyObject obj) => (PackIconFontAwesomeKind)obj.GetValue(IconProperty);
    public static void SetIcon(DependencyObject obj, PackIconFontAwesomeKind value) => obj.SetValue(IconProperty, value);
}