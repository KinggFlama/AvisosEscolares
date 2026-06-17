using AvisosMAUI.Models;

namespace AvisosMAUI.Services;

public class SesionService
{
    private const string ClaveTipoUsuario = "tipoUsuario";
    private const string ClaveIdUsuario = "idUsuario";
    private const string ClaveNombreUsuario = "nombreUsuario";
    private const string ClaveIdEscuela = "idEscuela";
    private const string ClaveIdGrupo = "idGrupo";
    private const string ClaveNombreGrupo = "nombreGrupo";
    private const string ClaveNombreEscuela = "nombreEscuela";

    public void GuardarSesionAlumno(Alumno alumno)
    {
        Preferences.Set(ClaveTipoUsuario, "Alumno");
        Preferences.Set(ClaveIdUsuario, alumno.Id);
        Preferences.Set(ClaveNombreUsuario, alumno.Nombre);
        Preferences.Set(ClaveIdEscuela, alumno.IdEscuela);
        Preferences.Set(ClaveIdGrupo, alumno.IdGrupo);
        Preferences.Set(ClaveNombreGrupo, alumno.NombreGrupo);
        Preferences.Set(ClaveNombreEscuela, alumno.NombreEscuela);
    }

    public void GuardarSesionMaestro(Maestro maestro)
    {
        Preferences.Set(ClaveTipoUsuario, "Maestro");
        Preferences.Set(ClaveIdUsuario, maestro.Id);
        Preferences.Set(ClaveNombreUsuario, maestro.Nombre);
        Preferences.Set(ClaveIdEscuela, maestro.IdEscuela);
        Preferences.Set(ClaveIdGrupo, maestro.IdGrupo);
        Preferences.Set(ClaveNombreGrupo, maestro.NombreGrupo);
        Preferences.Set(ClaveNombreEscuela, maestro.NombreEscuela);
    }

    public bool HaySesionActiva()
    {
        return Preferences.ContainsKey(ClaveTipoUsuario);
    }

    public string ObtenerTipoUsuario()
        => Preferences.Get(ClaveTipoUsuario, string.Empty);

    public int ObtenerIdUsuario()
        => Preferences.Get(ClaveIdUsuario, 0);

    public string ObtenerNombreUsuario()
        => Preferences.Get(ClaveNombreUsuario, string.Empty);

    public int ObtenerIdEscuela()
        => Preferences.Get(ClaveIdEscuela, 0);

    public int ObtenerIdGrupo()
        => Preferences.Get(ClaveIdGrupo, 0);

    public string ObtenerNombreGrupo()
        => Preferences.Get(ClaveNombreGrupo, string.Empty);

    public string ObtenerNombreEscuela()
        => Preferences.Get(ClaveNombreEscuela, string.Empty);

    public void CerrarSesion()
    {
        Preferences.Clear();
    }
}
