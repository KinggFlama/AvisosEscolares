using System.Collections.ObjectModel;
using System.Windows.Input;
using AvisosMAUI.Models;
using AvisosMAUI.Services;

namespace AvisosMAUI.ViewModels;

[QueryProperty(nameof(IdAlumno), "IdAlumno")]
public class AlumnoDetalleViewModel : BaseViewModel
{
    private readonly GruposService gruposService;
    private readonly AvisosService avisosService;
    private readonly SesionService sesionService;

    private int idAlumno;
    private string nombreAlumno = string.Empty;
    private string claveAlumno = string.Empty;
    private string nombreGrupo = string.Empty;
    private string tituloAviso = string.Empty;
    private string contenidoAviso = string.Empty;
    private DateTime fechaCaducidadAviso = DateTime.Today.AddDays(7);

    public ObservableCollection<AvisoPersonal> AvisosPersonales { get; } = new();

    public int IdAlumno
    {
        get => idAlumno;
        set
        {
            idAlumno = value;
            OnPropertyChanged();
            _ = CargarAsync();
        }
    }

    public string NombreAlumno
    {
        get => nombreAlumno;
        set { nombreAlumno = value; OnPropertyChanged(); }
    }

    public string ClaveAlumno
    {
        get => claveAlumno;
        set { claveAlumno = value; OnPropertyChanged(); }
    }

    public string NombreGrupo
    {
        get => nombreGrupo;
        set { nombreGrupo = value; OnPropertyChanged(); }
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

    public DateTime FechaMinimaAviso => DateTime.Today;

    public DateTime FechaCaducidadAviso
    {
        get => fechaCaducidadAviso;
        set { fechaCaducidadAviso = value; OnPropertyChanged(); }
    }

    public ICommand PublicarAvisoCommand { get; }

    public AlumnoDetalleViewModel(GruposService gruposService, AvisosService avisosService, SesionService sesionService)
    {
        this.gruposService = gruposService;
        this.avisosService = avisosService;
        this.sesionService = sesionService;
        Title = "Información del Alumno";

        PublicarAvisoCommand = new Command(async () => await PublicarAvisoAsync());
    }

    private async Task CargarAsync()
    {
        if (IsBusy) return;
        IsBusy = true;

        try
        {
            var detalle = await gruposService.ObtenerAlumnoDetalleAsync(idAlumno);

            if (detalle == null)
            {
                await Shell.Current.DisplayAlert("Error", "No se pudo cargar la información del alumno.", "OK");
                return;
            }

            NombreAlumno = detalle.Nombre;
            ClaveAlumno = detalle.Clave;
            NombreGrupo = detalle.NombreGrupo;

            AvisosPersonales.Clear();
            foreach (var aviso in detalle.AvisosPersonales)
                AvisosPersonales.Add(aviso);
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
            await Shell.Current.DisplayAlert("Aviso", "La fecha de vencimiento no puede ser anterior a hoy.", "OK");
            return;
        }

        IsBusy = true;

        try
        {
            var aviso = await avisosService.CrearAvisoPersonalAsync(new AvisoPersonalCrear
            {
                Titulo = TituloAviso,
                Contenido = ContenidoAviso,
                IdMaestro = sesionService.ObtenerIdUsuario(),
                IdAlumno = IdAlumno,
                FechaCaducidad = FechaCaducidadAviso
            });

            if (aviso == null)
            {
                await Shell.Current.DisplayAlert("Error", "No se pudo publicar el aviso personal.", "OK");
                return;
            }

            AvisosPersonales.Insert(0, aviso);
            TituloAviso = string.Empty;
            ContenidoAviso = string.Empty;
            FechaCaducidadAviso = DateTime.Today.AddDays(7);

            await Shell.Current.DisplayAlert("Listo", "El aviso personal fue publicado correctamente.", "OK");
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
}
