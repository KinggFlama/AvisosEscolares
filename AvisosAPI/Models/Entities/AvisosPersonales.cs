using System;
using System.Collections.Generic;

namespace AvisosAPI.Models.Entities;

public partial class AvisosPersonales
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string Contenido { get; set; } = null!;

    public int IdMaestro { get; set; }

    public int IdAlumno { get; set; }

    public DateTime FechaEnvio { get; set; }

    public DateTime FechaCaducidad { get; set; }

    public DateTime? FechaLectura { get; set; }

    public virtual Maestros IdMaestroNavigation { get; set; } = null!;

    public virtual Alumnos IdAlumnoNavigation { get; set; } = null!;
}
