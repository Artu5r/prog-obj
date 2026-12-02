using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class ZoomToFontConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double pct)
            {
                return pct / 100.0 * 20.0;
            }

            return 20.0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
