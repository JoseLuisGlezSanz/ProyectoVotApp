using System;
using System.Collections.Generic;

namespace VotAppApi.Models;

public partial class Candidato
{
    public int IdCandidato { get; set; }

    public string NombreCandidato { get; set; } = null!;

    public string PartidoCoalicion { get; set; } = null!;

    public virtual ICollection<Voto> Voto { get; set; } = new List<Voto>();
}
