using System;
using System.Collections.Generic;

namespace AvisosAPI.Models.Entities;

public partial class Escuelas
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public virtual ICollection<Alumnos> Alumnos { get; set; } = new List<Alumnos>();

    public virtual ICollection<Maestros> Maestros { get; set; } = new List<Maestros>();

    public virtual ICollection<Grupos> Grupos { get; set; } = new List<Grupos>();

    public virtual ICollection<AvisosGenerales> AvisosGenerales { get; set; } = new List<AvisosGenerales>();
}
