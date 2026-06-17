using System.Net.Http.Json;
using AvisosMAUI.Models;

namespace AvisosMAUI.Services;

public class AvisosService
{
    private readonly HttpClient http;

    public AvisosService(HttpClient http)
    {
        this.http = http;
    }

    public async Task<List<AvisoGeneral>> ObtenerAvisosGeneralesAsync(int idEscuela)
    {
        try
        {
            var resultado = await http.GetFromJsonAsync<List<AvisoGeneral>>($"api/avisos/generales/{idEscuela}");
            return resultado ?? new List<AvisoGeneral>();
        }
        catch
        {
            return new List<AvisoGeneral>();
        }
    }

    public async Task<List<AvisoPersonal>> ObtenerAvisosPersonalesAsync(int idAlumno)
    {
        try
        {
            var resultado = await http.GetFromJsonAsync<List<AvisoPersonal>>($"api/avisos/personales/{idAlumno}");
            return resultado ?? new List<AvisoPersonal>();
        }
        catch
        {
            return new List<AvisoPersonal>();
        }
    }

    public async Task<AvisoGeneral?> CrearAvisoGeneralAsync(AvisoGeneralCrear aviso)
    {
        try
        {
            var respuesta = await http.PostAsJsonAsync("api/avisos/generales", aviso);

            if (!respuesta.IsSuccessStatusCode)
                return null;

            return await respuesta.Content.ReadFromJsonAsync<AvisoGeneral>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<AvisoPersonal?> CrearAvisoPersonalAsync(AvisoPersonalCrear aviso)
    {
        try
        {
            var respuesta = await http.PostAsJsonAsync("api/avisos/personales", aviso);

            if (!respuesta.IsSuccessStatusCode)
                return null;

            return await respuesta.Content.ReadFromJsonAsync<AvisoPersonal>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> MarcarComoLeidoAsync(int idAviso)
    {
        try
        {
            var respuesta = await http.PutAsync($"api/avisos/personales/{idAviso}/leido", null);
            return respuesta.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
