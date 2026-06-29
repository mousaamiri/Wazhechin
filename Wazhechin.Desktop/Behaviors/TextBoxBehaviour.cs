using System.Windows;

namespace Wazhechin.Desktop.Behaviors;

public static class TextBoxBehaviour
{

    public static readonly DependencyProperty WaterMarkProperty;
    static TextBoxBehaviour()
    {
        WaterMarkProperty = DependencyProperty.RegisterAttached("WaterMark", typeof(string), typeof(TextBoxBehaviour), new PropertyMetadata(null));
    }

    public static string GetWaterMark(DependencyObject obj) => (string)obj.GetValue(WaterMarkProperty);

    public static void SetWaterMark(DependencyObject obj, string value) => obj.SetValue(WaterMarkProperty, value);

}