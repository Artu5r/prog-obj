using System.Globalization;

namespace ConvertersPracticeMauiApp.Converters
{
    public class PriorToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string p)
            {
                switch (p)
                {
                    case "Zwykły":
                        return Colors.Gray;
                    case "Ważny":
                        return Colors.Orange;
                    case "Pilny":
                        return Colors.Red;
                }
            }

            return Colors.Gray;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
