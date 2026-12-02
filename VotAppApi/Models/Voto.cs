using System;
using System.Collections.Generic;

namespace VotAppApi.Models;

public partial class Voto
{
    public long IdVoto { get; set; }

    public DateTime FechaHoraEmision { get; set; }

    public byte FkidListaNominal { get; set; }

    public int FkidCandidato { get; set; }

    public virtual Candidato FkidCandidatoNavigation { get; set; } = null!;

    public virtual ListaNominal FkidListaNominalNavigation { get; set; } = null!;
}
