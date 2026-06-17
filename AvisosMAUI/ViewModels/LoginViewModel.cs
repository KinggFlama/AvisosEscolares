using System.Windows.Input;
using AvisosMAUI.Services;
using AvisosMAUI.Views;

namespace AvisosMAUI.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AutenticacionService autenticacionService;
    private readonly SesionService sesionService;

    private string tipoUsuario = "Alumno";
    private string clave = string.Empty;
    private string contraseña = string.Empty;
    private string idEscuelaTexto = string.Empty;

    public List<string> TiposUsuario { get; } = new() { "Alumno", "Maestro" };

    public string TipoUsuario
    {
        get => tipoUsuario;
        set
        {
            tipoUsuario = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(EsMaestro));
        }
    }

    public bool EsMaestro => tipoUsuario == "Maestro";

    public string Clave
    {
        get => clave;
        set { clave = value; OnPropertyChanged(); }
    }

    public string Contraseña
    {
        get => contraseña;
        set { contraseña = value; OnPropertyChanged(); }
    }

    public string IdEscuelaTexto
    {
        get => idEscuelaTexto;
        set { idEscuelaTexto = value; OnPropertyChanged(); }
    }

    public ICommand LoginCommand { get; }

    public LoginViewModel(AutenticacionService autenticacionService, SesionService sesionService)
    {
        this.autenticacionService = autenticacionService;
        this.sesionService = sesionService;
        Title = "Iniciar Sesión";

        LoginCommand = new Command(async () => await LoginAsync());
    }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Clave) || string.IsNullOrWhiteSpace(Contraseña))
        {
            await Shell.Current.DisplayAlert("Error", "Ingresa tu clave y contraseña.", "OK");
            return;
        }

        IsBusy = true;

        try
        {
            if (EsMaestro)
            {
                if (!int.TryParse(IdEscuelaTexto, out var idEscuela))
                {
                    await Shell.Current.DisplayAlert("Error", "Ingresa el identificador de la escuela.", "OK");
                    return;
                }

                var maestro = await autenticacionService.LoginMaestroAsync(Clave, Contraseña, idEscuela);

                if (maestro == null)
                {
                    await Shell.Current.DisplayAlert("Error", "Datos de acceso incorrectos.", "OK");
                    return;
                }

                sesionService.GuardarSesionMaestro(maestro);
                await Shell.Current.GoToAsync($"//{nameof(MaestroInicioView)}");
            }
            else
            {
                var alumno = await autenticacionService.LoginAlumnoAsync(Clave, Contraseña);

                if (alumno == null)
                {
                    await Shell.Current.DisplayAlert("Error", "Datos de acceso incorrectos.", "OK");
                    return;
                }

                sesionService.GuardarSesionAlumno(alumno);
                await Shell.Current.GoToAsync($"//{nameof(AlumnoInicioView)}");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
