namespace AvisosMAUI.Models;

public class AvisoPersonalCrear
{
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public int IdMaestro { get; set; }
    public int IdAlumno { get; set; }
    public DateTime FechaCaducidad { get; set; }
}
