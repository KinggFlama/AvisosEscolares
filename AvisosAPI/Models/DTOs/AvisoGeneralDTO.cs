namespace AvisosAPI.DTOs;

public class AvisoGeneralResponseDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaPublicacion { get; set; }
    public DateTime FechaCaducidad { get; set; }
}

public class AvisoGeneralRequestDTO
{
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public int IdEscuela { get; set; }
    public DateTime FechaCaducidad { get; set; }
}
