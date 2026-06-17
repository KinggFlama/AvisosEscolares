using AvisosMAUI.ViewModels;

namespace AvisosMAUI.Views;

public partial class MaestroInicioView : ContentPage
{
    private readonly MaestroInicioViewModel viewModel;

    public MaestroInicioView(MaestroInicioViewModel vm)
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
