using AvisosMAUI.ViewModels;

namespace AvisosMAUI.Views;

public partial class AlumnoInicioView : ContentPage
{
    private readonly AlumnoInicioViewModel viewModel;

    public AlumnoInicioView(AlumnoInicioViewModel vm)
    {
        InitializeComponent();
        viewModel = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.CargarAsync();
    }
}
