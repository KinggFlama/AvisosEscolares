using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using AvisosMAUI.Models;
using AvisosMAUI.Services;
using AvisosMAUI.Views;

namespace AvisosMAUI.ViewModels;

public class MaestroInicioViewModel : BaseViewModel
{
    private readonly GruposService gruposService;
    private readonly AvisosService avisosService;
    private readonly SesionService sesionService;

    private List<AlumnoGrupo> listaAlumnos = new();
    private string textoBusqueda = string.Empty;
    private string tituloAviso = string.Empty;
    private string contenidoAviso = string.Empty;
    private DateTime fechaCaducidadAviso = DateTime.Today.AddDays(7);

    public ObservableCollection<AlumnoGrupo> Alumnos { get; } = new();

    public string NombreMaestro => sesionService.ObtenerNombreUsuario();
    public string NombreGrupo => sesionService.ObtenerNombreGrupo();
    public string NombreEscuela => sesionService.ObtenerNombreEscuela();
    public DateTime FechaMinimaAviso => DateTime.Today;

    public string TextoBusqueda
    {
        get => textoBusqueda;
        set
        {
            textoBusqueda = value;
            OnPropertyChanged();
            Filtrar();
        }
    }

    public string TituloAviso
    {
        get => tituloAviso;
        set { tituloAviso = value; OnPropertyChanged(); }
    }

    public string ContenidoAviso
    {
        get => contenidoAviso;
        set { contenidoAviso = value; OnPropertyChanged(); }
    }

    public DateTime FechaCaducidadAviso
    {
        get => fechaCaducidadAviso;
        set { fechaCaducidadAviso = value; OnPropertyChanged(); }
    }

    public ICommand CargarCommand { get; }
    public ICommand PublicarAvisoCommand { get; }
    public ICommand AbrirAlumnoCommand { get; }
    public ICommand CerrarSesionCommand { get; }

    public MaestroInicioViewModel(GruposService gruposService, AvisosService avisosService, SesionService sesionService)
    {
        this.gruposService = gruposService;
        this.avisosService = avisosService;
        this.sesionService = sesionService;
        Title = "Mi Grupo";

        CargarCommand = new Command(async () => await CargarAsync());
        PublicarAvisoCommand = new Command(async () => await PublicarAvisoAsync());
        AbrirAlumnoCommand = new Command<AlumnoGrupo>(async (alumno) => await AbrirAlumnoAsync(alumno));
        CerrarSesionCommand = new Command(async () => await CerrarSesionAsync());
    }

    public async Task CargarAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var grupo = await gruposService.ObtenerGrupoAsync(sesionService.ObtenerIdGrupo());

            if (grupo == null)
            {
                await Shell.Current.DisplayAlert("Error", "No se pudo cargar la información del grupo.", "OK");
                return;
            }

            listaAlumnos = grupo.Alumnos;
            Filtrar();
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

    private void Filtrar()
    {
        Alumnos.Clear();

        var resultado = listaAlumnos
            .Where(a => string.IsNullOrWhiteSpace(textoBusqueda) || a.Nombre.Contains(textoBusqueda, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var alumno in resultado)
            Alumnos.Add(alumno);
    }

    private async Task PublicarAvisoAsync()
    {
        if (IsBusy) return;

        if (string.IsNullOrWhiteSpace(TituloAviso))
        {
            await Shell.Current.DisplayAlert("Aviso", "Escribe el título del aviso.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(ContenidoAviso))
        {
            await Shell.Current.DisplayAlert("Aviso", "Escribe el contenido del aviso.", "OK");
            return;
        }

        if (FechaCaducidadAviso.Date < DateTime.Today)
        {
            await Shell.Current.DisplayAlert("Aviso", "La fecha de caducidad no puede ser anterior a hoy.", "OK");
            return;
        }

        IsBusy = true;

        try
        {
            var aviso = await avisosService.CrearAvisoGeneralAsync(new AvisoGeneralCrear
            {
                Titulo = TituloAviso,
                Contenido = ContenidoAviso,
                IdEscuela = sesionService.ObtenerIdEscuela(),
                FechaCaducidad = FechaCaducidadAviso
            });

            if (aviso == null)
            {
                await Shell.Current.DisplayAlert("Error", "No se pudo publicar el aviso.", "OK");
                return;
            }

            TituloAviso = string.Empty;
            ContenidoAviso = string.Empty;
            FechaCaducidadAviso = DateTime.Today.AddDays(7);

            await Shell.Current.DisplayAlert("Listo", "El aviso fue publicado correctamente.", "OK");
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

    private async Task AbrirAlumnoAsync(AlumnoGrupo alumno)
    {
        if (alumno == null) return;

        await Shell.Current.GoToAsync(nameof(AlumnoDetalleView), new Dictionary<string, object>
        {
            ["IdAlumno"] = alumno.Id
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
