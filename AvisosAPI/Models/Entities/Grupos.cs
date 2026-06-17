using System;
using System.Collections.Generic;

namespace AvisosAPI.Models.Entities;

public partial class Grupos
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int IdEscuela { get; set; }

    public virtual Escuelas IdEscuelaNavigation { get; set; } = null!;

    public virtual ICollection<Alumnos> Alumnos { get; set; } = new List<Alumnos>();

    public virtual ICollection<Maestros> Maestros { get; set; } = new List<Maestros>();
}
