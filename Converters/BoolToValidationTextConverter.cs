using System.Globalization;

namespace HelloMaui.Converters;

public class BoolToValidationTextConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isValid)
        {
            return isValid ? "Card number is valid" : "Card number is invalid";
        }

        return "Enter card number";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
