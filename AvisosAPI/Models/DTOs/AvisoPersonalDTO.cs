namespace AvisosAPI.DTOs;

public class AvisoPersonalResponseDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public string NombreMaestro { get; set; } = string.Empty;
    public DateTime FechaEnvio { get; set; }
    public DateTime FechaCaducidad { get; set; }
    public DateTime? FechaLectura { get; set; }
}

public class AvisoPersonalRequestDTO
{
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public int IdMaestro { get; set; }
    public int IdAlumno { get; set; }
    public DateTime FechaCaducidad { get; set; }
}
