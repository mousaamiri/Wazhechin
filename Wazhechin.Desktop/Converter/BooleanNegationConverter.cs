using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Wazhechin.Desktop.Converter
{
	public class BooleanNegationConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is bool b)
				return !b;

			return DependencyProperty.UnsetValue;
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			if (value is bool b)
				return !b;

			return DependencyProperty.UnsetValue;
		}
	}

}
