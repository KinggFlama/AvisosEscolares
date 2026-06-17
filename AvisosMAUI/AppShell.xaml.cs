namespace AvisosMAUI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(Views.AvisoDetalleView), typeof(Views.AvisoDetalleView));
        Routing.RegisterRoute(nameof(Views.AlumnoDetalleView), typeof(Views.AlumnoDetalleView));
    }
}
