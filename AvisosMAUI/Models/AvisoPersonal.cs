namespace AvisosMAUI.Models;

public class AvisoPersonal
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public string NombreMaestro { get; set; } = string.Empty;
    public DateTime FechaEnvio { get; set; }
    public DateTime FechaCaducidad { get; set; }
    public DateTime? FechaLectura { get; set; }
}
