namespace AvisosAPI.DTOs;

public class AlumnoResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public int IdEscuela { get; set; }
    public int IdGrupo { get; set; }
    public string NombreGrupo { get; set; } = string.Empty;
    public string NombreEscuela { get; set; } = string.Empty;
}

public class AlumnoGrupoResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
}

public class AlumnoDetalleResponseDTO
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public string NombreGrupo { get; set; } = string.Empty;
    public List<AvisoPersonalResponseDTO> AvisosPersonales { get; set; } = new();
}
