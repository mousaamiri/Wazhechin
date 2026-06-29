using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
using Wazhechin.Model;

namespace Wazhechin.Desktop.Converter
{
    public class ComboBoxOriginalValueConverter:IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is null)
                return null;
            var id = (int) value;
            if (id == 0)
                return "یافت نشد";

            var comboBox = parameter as ComboBox;
            var lookup = comboBox?.ItemsSource?.OfType<BookCategory>().SingleOrDefault(x => x.Id == id);
            return lookup!=null ?  $"اصل:  {lookup.Title}" : "یافت نشد";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
