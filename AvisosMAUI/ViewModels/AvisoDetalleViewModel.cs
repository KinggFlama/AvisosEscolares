using System.Windows.Input;
using AvisosMAUI.Models;
using AvisosMAUI.Services;

namespace AvisosMAUI.ViewModels;

[QueryProperty(nameof(AvisoPersonal), "AvisoPersonal")]
public class AvisoDetalleViewModel : BaseViewModel
{
    private readonly AvisosService avisosService;

    private AvisoPersonal aviso = new();

    public AvisoPersonal AvisoPersonal
    {
        get => aviso;
        set
        {
            aviso = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Titulo));
            OnPropertyChanged(nameof(Contenido));
            OnPropertyChanged(nameof(NombreMaestro));
            OnPropertyChanged(nameof(FechaEnvio));
            OnPropertyChanged(nameof(FechaLectura));
            MarcarLeidoSiCorresponde();
        }
    }

    public string Titulo => aviso.Titulo;
    public string Contenido => aviso.Contenido;
    public string NombreMaestro => aviso.NombreMaestro;
    public DateTime FechaEnvio => aviso.FechaEnvio;
    public DateTime? FechaLectura => aviso.FechaLectura;

    public ICommand RegresarCommand { get; }

    public AvisoDetalleViewModel(AvisosService avisosService)
    {
        this.avisosService = avisosService;
        Title = "Detalle del Aviso";

        RegresarCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    private async void MarcarLeidoSiCorresponde()
    {
        if (aviso.FechaLectura != null) return;

        var ok = await avisosService.MarcarComoLeidoAsync(aviso.Id);

        if (ok)
        {
            aviso.FechaLectura = DateTime.Now;
            OnPropertyChanged(nameof(FechaLectura));
        }
    }
}
