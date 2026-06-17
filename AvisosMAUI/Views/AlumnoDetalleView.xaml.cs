using AvisosMAUI.ViewModels;

namespace AvisosMAUI.Views;

public partial class AlumnoDetalleView : ContentPage
{
    public AlumnoDetalleView(AlumnoDetalleViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
