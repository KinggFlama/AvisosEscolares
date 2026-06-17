namespace AvisosAPI.DTOs;

public class LoginAlumnoRequestDTO
{
    public string Clave { get; set; } = string.Empty;
    public string Contraseña { get; set; } = string.Empty;
}

public class LoginMaestroRequestDTO
{
    public string Clave { get; set; } = string.Empty;
    public string Contraseña { get; set; } = string.Empty;
    public int IdEscuela { get; set; }
}
