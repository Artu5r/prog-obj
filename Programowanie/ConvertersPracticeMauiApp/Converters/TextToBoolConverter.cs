using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class TextToBoolConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string txt)
            {
                return !string.IsNullOrWhiteSpace(txt);
            }

            return false;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
