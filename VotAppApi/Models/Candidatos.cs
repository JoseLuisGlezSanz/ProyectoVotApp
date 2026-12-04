using System;
using System.Collections.Generic;

namespace VotAppApi.Models;

public partial class Candidatos
{
    public int IdCandidato { get; set; }

    public string NombreCandidato { get; set; } = null!;

    public string PartidoCoalicion { get; set; } = null!;

    public virtual ICollection<Votos> Votos { get; set; } = new List<Votos>();
}
