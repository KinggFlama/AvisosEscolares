using AvisosMAUI.Services;

namespace AvisosMAUI.Views;

public partial class SplashView : ContentPage
{
    private readonly SesionService sesionService;

    public SplashView(SesionService sesionService)
    {
        InitializeComponent();
        this.sesionService = sesionService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await Task.Delay(900);

        if (sesionService.HaySesionActiva())
        {
            if (sesionService.ObtenerTipoUsuario() == "Maestro")
                await Shell.Current.GoToAsync($"//{nameof(MaestroInicioView)}");
            else
                await Shell.Current.GoToAsync($"//{nameof(AlumnoInicioView)}");
        }
        else
        {
            await Shell.Current.GoToAsync($"//{nameof(LoginView)}");
        }
    }
}
