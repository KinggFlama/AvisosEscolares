using System.Net.Http.Json;
using AvisosMAUI.Models;

namespace AvisosMAUI.Services;

public class AutenticacionService
{
    private readonly HttpClient http;
    private const string EndpointAlumno = "api/autenticacion/alumno";
    private const string EndpointMaestro = "api/autenticacion/maestro";

    public AutenticacionService(HttpClient http)
    {
        this.http = http;
    }

    public async Task<Alumno?> LoginAlumnoAsync(string clave, string contraseña)
    {
        try
        {
            var datos = new LoginAlumno { Clave = clave, Contraseña = contraseña };
            var respuesta = await http.PostAsJsonAsync(EndpointAlumno, datos);

            if (respuesta.IsSuccessStatusCode)
                return await respuesta.Content.ReadFromJsonAsync<Alumno>();

            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task<Maestro?> LoginMaestroAsync(string clave, string contraseña, int idEscuela)
    {
        try
        {
            var datos = new LoginMaestro { Clave = clave, Contraseña = contraseña, IdEscuela = idEscuela };
            var respuesta = await http.PostAsJsonAsync(EndpointMaestro, datos);

            if (respuesta.IsSuccessStatusCode)
                return await respuesta.Content.ReadFromJsonAsync<Maestro>();

            return null;
        }
        catch
        {
            return null;
        }
    }
}
