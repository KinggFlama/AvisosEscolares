using System.Globalization;

namespace AvisosMAUI.Converters;

public class LeidoColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var fechaLectura = value as DateTime?;

        if (fechaLectura == null)
            return Color.FromArgb("#3B82F6");

        return Color.FromArgb("#ACACAC");
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
