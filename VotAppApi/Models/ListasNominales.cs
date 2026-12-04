using System;
using System.Collections.Generic;

namespace VotAppApi.Models;

public partial class ListasNominales
{
    public byte IdListaNominal { get; set; }

    public string NombreEstado { get; set; } = null!;

    public bool Activa { get; set; }

    public virtual ICollection<Administradores> Administradores { get; set; } = new List<Administradores>();

    public virtual ICollection<Votantes> Votantes { get; set; } = new List<Votantes>();

    public virtual ICollection<Votos> Votos { get; set; } = new List<Votos>();
}
