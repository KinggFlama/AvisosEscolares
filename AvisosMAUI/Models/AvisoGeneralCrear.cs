namespace AvisosMAUI.Models;

public class AvisoGeneralCrear
{
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public int IdEscuela { get; set; }
    public DateTime FechaCaducidad { get; set; }
}
