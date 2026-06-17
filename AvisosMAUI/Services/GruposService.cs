using System.Net.Http.Json;
using AvisosMAUI.Models;

namespace AvisosMAUI.Services;

public class GruposService
{
    private readonly HttpClient http;

    public GruposService(HttpClient http)
    {
        this.http = http;
    }

    public async Task<Grupo?> ObtenerGrupoAsync(int idGrupo)
    {
        try
        {
            return await http.GetFromJsonAsync<Grupo>($"api/grupos/{idGrupo}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<AlumnoDetalle?> ObtenerAlumnoDetalleAsync(int idAlumno)
    {
        try
        {
            return await http.GetFromJsonAsync<AlumnoDetalle>($"api/grupos/alumnos/{idAlumno}");
        }
        catch
        {
            return null;
        }
    }
}
