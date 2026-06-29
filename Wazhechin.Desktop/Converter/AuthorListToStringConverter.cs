using System.Globalization;
using System.Windows.Data;
using Wazhechin.Model;

namespace Wazhechin.Desktop.Converter;

public class AuthorListToStringConverter :IValueConverter
{

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is IEnumerable<Author> authors)
        {
            return string.Join(", ", authors.Select(a => a.FullName));
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}