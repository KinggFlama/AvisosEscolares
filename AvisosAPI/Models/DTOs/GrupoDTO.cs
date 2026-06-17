namespace AvisosAPI.DTOs;

public class GrupoResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string NombreEscuela { get; set; } = string.Empty;
    public List<AlumnoGrupoResponseDTO> Alumnos { get; set; } = new();
}
