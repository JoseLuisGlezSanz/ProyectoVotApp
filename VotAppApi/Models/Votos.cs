using System;
using System.Collections.Generic;

namespace VotAppApi.Models;

public partial class Votos
{
    public long IdVoto { get; set; }

    public DateTime FechaHoraEmision { get; set; }

    public byte FkidListaNominal { get; set; }

    public int FkidCandidato { get; set; }

    public virtual Candidatos FkidCandidatoNavigation { get; set; } = null!;

    public virtual ListasNominales FkidListaNominalNavigation { get; set; } = null!;
}
