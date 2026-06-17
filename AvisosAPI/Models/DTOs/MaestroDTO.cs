namespace AvisosAPI.DTOs;

public class MaestroResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public int IdEscuela { get; set; }
    public int IdGrupo { get; set; }
    public string NombreGrupo { get; set; } = string.Empty;
    public string NombreEscuela { get; set; } = string.Empty;
}
