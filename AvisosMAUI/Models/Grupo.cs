namespace AvisosMAUI.Models;

public class Grupo
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string NombreEscuela { get; set; } = string.Empty;
    public List<AlumnoGrupo> Alumnos { get; set; } = new();
}
