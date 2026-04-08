using System.Globalization;
using System.Windows.Data;

namespace Youmii.Features.Games.Chess.Converters;



public sealed class BoolToTagConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true ? "Selected" : null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value?.ToString() == "Selected";
    }
}
