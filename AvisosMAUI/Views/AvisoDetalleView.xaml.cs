using AvisosMAUI.ViewModels;

namespace AvisosMAUI.Views;

public partial class AvisoDetalleView : ContentPage
{
    public AvisoDetalleView(AvisoDetalleViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
