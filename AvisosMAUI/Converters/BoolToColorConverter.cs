using System.Globalization;

namespace AvisosMAUI.Converters;

public class BoolToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var activo = value is bool valor && valor;
        var opciones = (parameter as string ?? "").Split('|');

        if (opciones.Length < 2)
            return Color.FromArgb("#1F2937");

        return Color.FromArgb(activo ? opciones[0] : opciones[1]);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
