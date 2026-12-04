using System;
using System.Collections.Generic;

namespace VotAppApi.Models;

public partial class Votantes
{
    public string ClaveElector { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public DateOnly FechaNacimiento { get; set; }

    public string Telefono { get; set; } = null!;

    public bool EstadoCredencial { get; set; }

    public bool EstatusVotacion { get; set; }

    public string Contraseña { get; set; } = null!;

    public byte FkidListaNominal { get; set; }

    public virtual ListasNominales FkidListaNominalNavigation { get; set; } = null!;
}
