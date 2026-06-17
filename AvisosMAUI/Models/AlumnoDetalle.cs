namespace AvisosMAUI.Models;

public class AlumnoDetalle
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public string NombreGrupo { get; set; } = string.Empty;
    public List<AvisoPersonal> AvisosPersonales { get; set; } = new();
}
