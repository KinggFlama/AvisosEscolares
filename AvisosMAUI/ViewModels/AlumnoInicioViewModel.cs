using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AvisosMAUI.Models;
using AvisosMAUI.Services;
using AvisosMAUI.Views;

namespace AvisosMAUI.ViewModels;

public class AlumnoInicioViewModel : BaseViewModel
{
    private readonly AvisosService avisosService;
    private readonly SesionService sesionService;

    private string vistaActual = "Personales";
    private int avisosNoLeidos;

    public ObservableCollection<AvisoGeneral> AvisosGenerales { get; } = new();
    public ObservableCollection<AvisoPersonal> AvisosPersonales { get; } = new();

    public string NombreAlumno => sesionService.ObtenerNombreUsuario();
    public string NombreGrupo => sesionService.ObtenerNombreGrupo();
    public string NombreEscuela => sesionService.ObtenerNombreEscuela();

    public string VistaActual
    {
        get => vistaActual;
        set
        {
            vistaActual = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(MostrarGenerales));
            OnPropertyChanged(nameof(MostrarPersonales));
        }
    }

    public bool MostrarGenerales => vistaActual == "Generales";
    public bool MostrarPersonales => vistaActual == "Personales";

    public int AvisosNoLeidos
    {
        get => avisosNoLeidos;
        set
        {
            avisosNoLeidos = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HayAvisosNoLeidos));
        }
    }

    public bool HayAvisosNoLeidos => avisosNoLeidos > 0;

    public ICommand CargarCommand { get; }
    public ICommand MostrarGeneralesCommand { get; }
    public ICommand MostrarPersonalesCommand { get; }
    public ICommand AbrirAvisoCommand { get; }
    public ICommand CerrarSesionCommand { get; }

    public AlumnoInicioViewModel(AvisosService avisosService, SesionService sesionService)
    {
        this.avisosService = avisosService;
        this.sesionService = sesionService;
        Title = "Avisos Escolares";

        CargarCommand = new Command(async () => await CargarAsync());
        MostrarGeneralesCommand = new Command(() => VistaActual = "Generales");
        MostrarPersonalesCommand = new Command(() => VistaActual = "Personales");
        AbrirAvisoCommand = new Command<AvisoPersonal>(async (aviso) => await AbrirAvisoAsync(aviso));
        CerrarSesionCommand = new Command(async () => await CerrarSesionAsync());
    }

    public async Task CargarAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var generales = await avisosService.ObtenerAvisosGeneralesAsync(sesionService.ObtenerIdEscuela());
            AvisosGenerales.Clear();
            foreach (var aviso in generales)
                AvisosGenerales.Add(aviso);

            var personales = await avisosService.ObtenerAvisosPersonalesAsync(sesionService.ObtenerIdUsuario());
            AvisosPersonales.Clear();
            foreach (var aviso in personales)
                AvisosPersonales.Add(aviso);

            AvisosNoLeidos = personales.Count(a => a.FechaLectura == null);
        }
        catch
        {
            await Shell.Current.DisplayAlert("Error", "No se pudo conectar con el servidor.", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task AbrirAvisoAsync(AvisoPersonal aviso)
    {
        if (aviso == null) return;

        await Shell.Current.GoToAsync(nameof(AvisoDetalleView), new Dictionary<string, object>
        {
            ["AvisoPersonal"] = aviso
        });
    }

    private async Task CerrarSesionAsync()
    {
        bool confirmar = await Shell.Current.DisplayAlert("Cerrar Sesión", "¿Deseas cerrar tu sesión?", "Sí", "Cancelar");

        if (!confirmar) return;

        sesionService.CerrarSesion();
        await Shell.Current.GoToAsync($"//{nameof(LoginView)}");
    }
}
