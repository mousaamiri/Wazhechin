using MahApps.Metro.IconPacks;
using System.Globalization;
using System.Windows.Data;

namespace Wazhechin.Desktop.Converter;

public class EnumToFontAwesomeMahAppIconConverter : IValueConverter
{
    //public string Suffix { get; set; } = "20"; 

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value == null) return null;

        string symbolName = value.ToString();
        string iconName = $"{symbolName}";
        if (Enum.TryParse(typeof(PackIconFontAwesomeKind), iconName, out var result))
            return (PackIconFontAwesomeKind)result;
        return PackIconFontAwesomeKind.CircleQuestionSolid;//default icon if not found
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

