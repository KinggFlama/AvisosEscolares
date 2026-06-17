using Microsoft.Extensions.Logging;
using AvisosMAUI.Services;
using AvisosMAUI.ViewModels;
using AvisosMAUI.Views;

namespace AvisosMAUI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton(new HttpClient
        {
            BaseAddress = new Uri("https://avisosescolares.duckdns.org")
        });

        builder.Services.AddSingleton<SesionService>();
        builder.Services.AddSingleton<AutenticacionService>();
        builder.Services.AddSingleton<AvisosService>();
        builder.Services.AddSingleton<GruposService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<AlumnoInicioViewModel>();
        builder.Services.AddTransient<AvisoDetalleViewModel>();
        builder.Services.AddTransient<MaestroInicioViewModel>();
        builder.Services.AddTransient<AlumnoDetalleViewModel>();

        builder.Services.AddTransient<SplashView>();
        builder.Services.AddTransient<LoginView>();
        builder.Services.AddTransient<AlumnoInicioView>();
        builder.Services.AddTransient<AvisoDetalleView>();
        builder.Services.AddTransient<MaestroInicioView>();
        builder.Services.AddTransient<AlumnoDetalleView>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
