using System;
using System.Collections.Generic;

namespace AvisosAPI.Models.Entities;

public partial class AvisosGenerales
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string Contenido { get; set; } = null!;

    public int IdEscuela { get; set; }

    public DateTime FechaPublicacion { get; set; }

    public DateTime FechaCaducidad { get; set; }

    public virtual Escuelas IdEscuelaNavigation { get; set; } = null!;
}
