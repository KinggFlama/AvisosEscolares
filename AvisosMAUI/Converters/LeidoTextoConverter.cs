using System.Globalization;

namespace AvisosMAUI.Converters;

public class LeidoTextoConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var fechaLectura = value as DateTime?;

        if (fechaLectura == null)
            return "Nuevo";

        return "Leido";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
