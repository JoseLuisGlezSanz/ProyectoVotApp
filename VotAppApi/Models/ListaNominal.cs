using System;
using System.Collections.Generic;

namespace VotAppApi.Models;

public partial class ListaNominal
{
    public byte IdListaNominal { get; set; }

    public string NombreEstado { get; set; } = null!;

    public bool Activa { get; set; }

    public virtual ICollection<Administrador> Administrador { get; set; } = new List<Administrador>();

    public virtual ICollection<Votante> Votante { get; set; } = new List<Votante>();

    public virtual ICollection<Voto> Voto { get; set; } = new List<Voto>();
}
