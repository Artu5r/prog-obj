using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class CountToProgConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double cnt)
            {
                return cnt / 20.0;
            }

            if (value is int n)
            {
                return n / 20.0;
            }

            return 0.0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
