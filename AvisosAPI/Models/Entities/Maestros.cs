using System;
using System.Collections.Generic;

namespace AvisosAPI.Models.Entities;

public partial class Maestros
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public int IdEscuela { get; set; }

    public int IdGrupo { get; set; }

    public virtual Escuelas IdEscuelaNavigation { get; set; } = null!;

    public virtual Grupos IdGrupoNavigation { get; set; } = null!;

    public virtual ICollection<AvisosPersonales> AvisosPersonales { get; set; } = new List<AvisosPersonales>();
}
