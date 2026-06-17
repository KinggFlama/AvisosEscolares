namespace AvisosMAUI.Models;

public class AvisoGeneral
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaPublicacion { get; set; }
    public DateTime FechaCaducidad { get; set; }
}
