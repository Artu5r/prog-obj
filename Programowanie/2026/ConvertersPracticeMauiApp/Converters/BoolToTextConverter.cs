using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class BoolToTextConverter : IValueConverter
    {
        public string TrueMessage { get; set; } = string.Empty;
        public string FalseMessage { get; set; } = string.Empty;

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isAvailable)
            {
                return isAvailable ? TrueMessage : FalseMessage;
            }

            return FalseMessage;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
