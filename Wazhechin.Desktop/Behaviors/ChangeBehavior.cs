using System.Drawing;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using Wazhechin.Desktop.Converter;
using Wazhechin.Desktop.Views.BaseView;

namespace Wazhechin.Desktop.Behaviors;

public static class ChangeBehavior
{
    public static readonly DependencyProperty IsActiveProperty;
    public static readonly DependencyProperty IsChangedProperty;
    public static readonly DependencyProperty OriginalValueProperty;
    public static readonly DependencyProperty OriginalValueConverterProperty;
    private static Dictionary<Type, DependencyProperty> _defaultProperties;

    static ChangeBehavior()
    {
        IsActiveProperty = DependencyProperty.RegisterAttached("IsActive", typeof(bool), typeof(ChangeBehavior),
            new PropertyMetadata(false, OnIsActiveChanged));
        IsChangedProperty = DependencyProperty.RegisterAttached("IsChanged", typeof(bool), typeof(ChangeBehavior),
            new PropertyMetadata(false));
        OriginalValueProperty = DependencyProperty.RegisterAttached("OriginalValue", typeof(object),
            typeof(ChangeBehavior), new PropertyMetadata(null));
        OriginalValueConverterProperty = DependencyProperty.RegisterAttached("OriginalValueConverter",
            typeof(IValueConverter), typeof(ChangeBehavior), new PropertyMetadata(new OriginalValueConverter()));

        _defaultProperties = new Dictionary<Type, DependencyProperty>()
        {
            [typeof(TextBox)] = TextBox.TextProperty,
            [typeof(ComboBox)] = Selector.SelectedValueProperty,
            
        };

    }

    private static void OnIsActiveChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Control controlElement && _defaultProperties.ContainsKey(controlElement.GetType()))
        {
            if (e.NewValue is true)
            {
                var binding = BindingOperations.GetBinding(d, _defaultProperties[d.GetType()]);
                if (binding != null)
                {
                    var path = binding.Path.Path;

                    BindingOperations.SetBinding(d, IsChangedProperty, new Binding(path + "IsChanged"));
                    BindingOperations.SetBinding(d, OriginalValueProperty, new Binding(path + "OriginalValue") { Converter = GetOriginalValueConverter(d),ConverterParameter = d });
                    controlElement.Style = CreateStyle(d.GetType(), controlElement.Style);

                }
                else
                {
                    BindingOperations.ClearBinding(d, IsChangedProperty);
                    BindingOperations.ClearBinding(d, OriginalValueProperty);
                }
            }
        }
    }

    private static Style CreateStyle(Type type, Style baseStyle)
    {
        var style = new Style() { TargetType = type, BasedOn = baseStyle };
        style.Setters.Add(new Setter(ToolTipService.BetweenShowDelayProperty, 0));
        style.Setters.Add(new Setter(ToolTipService.ShowDurationProperty, 9000));
        style.Setters.Add(new Setter(Control.BackgroundProperty,
            new DynamicResourceExtension("MahApps.Brushes.Control.Background")
            ));

        var isChangedTrigger = CreateIsChangedTrigger();
        var validationTrigger = CreateValidationTrigger();

        style.Triggers.Add(isChangedTrigger);
        style.Triggers.Add(validationTrigger);

        return style;
    }

    private static DataTrigger CreateIsChangedTrigger()
    {
        var isChangedTrigger = new DataTrigger()
        {
            Binding = new Binding
            {
                RelativeSource = new RelativeSource(RelativeSourceMode.Self),
                Path = new PropertyPath(IsChangedProperty)
            },
            Value = true
        };
        isChangedTrigger.Setters.Add(new Setter(Control.BackgroundProperty,
            new DynamicResourceExtension("MahApps.Brushes.Accent4")
            ));
        isChangedTrigger.Setters.Add(new Setter(FrameworkElement.ToolTipProperty, new Binding
        {
            RelativeSource = new RelativeSource(RelativeSourceMode.Self),
            Path = new PropertyPath(OriginalValueProperty)
        }));
        isChangedTrigger.Setters.Add(new Setter(ToolTipService.InitialShowDelayProperty, 0));
        return isChangedTrigger;
    }
    private static Trigger CreateValidationTrigger()
    {
        var validationTrigger = new Trigger
        {
            Property = Validation.HasErrorProperty,
            Value = true
        };

        validationTrigger.Setters.Add(new Setter(
            Control.BackgroundProperty,
           new DynamicResourceExtension("MahApps.Brushes.ValidationSummary4")
           ));

        validationTrigger.Setters.Add(new Setter(
            ToolTipService.HorizontalOffsetProperty, -10.0));

        validationTrigger.Setters.Add(new Setter(
            ToolTipService.PlacementProperty, PlacementMode.Left));
        return validationTrigger;
    }

    public static bool GetIsActive(DependencyObject obj) => (bool)obj.GetValue(IsActiveProperty);
    public static void SetIsActive(DependencyObject obj, bool value) => obj.SetValue(IsActiveProperty, value);

    public static bool GetIsChanged(DependencyObject obj) => (bool)obj.GetValue(IsChangedProperty);
    public static void SetIsChanged(DependencyObject obj, bool value) => obj.SetValue(IsChangedProperty, value);

    public static object GetOriginalValue(DependencyObject obj) => (object)obj.GetValue(OriginalValueProperty);

    public static void SetOriginalValue(DependencyObject obj, object value) =>
        obj.SetValue(OriginalValueProperty, value);

    public static IValueConverter GetOriginalValueConverter(DependencyObject obj) =>
        (IValueConverter)obj.GetValue(OriginalValueConverterProperty);

    public static void SetOriginalValueConverter(DependencyObject obj, IValueConverter value) =>
        obj.SetValue(OriginalValueConverterProperty, value);
}