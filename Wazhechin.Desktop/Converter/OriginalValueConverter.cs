using System.Globalization;
using System.Windows.Data;

namespace Wazhechin.Desktop.Converter
{
    public class OriginalValueConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value != null)
            {
                var valueText = value.ToString();
                return $"اصل: {value} ";
            }
            return value;
        }

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
